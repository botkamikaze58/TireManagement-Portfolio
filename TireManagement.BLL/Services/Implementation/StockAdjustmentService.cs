using Microsoft.EntityFrameworkCore;
using TireManagement.BLL.VModels.Inventory;
using TireManagement.DAL.Entities.Inventory;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

public class StockAdjustmentService : IStockAdjustmentService
{
    private readonly IUnitOfWork _unit;
    private readonly IInventoryService _inventoryService;

    public StockAdjustmentService(
        IUnitOfWork unit,
        IInventoryService inventoryService)
    {
        _unit = unit;
        _inventoryService = inventoryService;
    }

    public async Task<IEnumerable<StockAdjustment>>
        GetAllAsync()
    {
        return await _unit.StockAdjustments
            .GetQueryable()
            .Include(x => x.Warehouse)
            .Include(x => x.Details)
                .ThenInclude(x => x.Product)
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.AdjustmentDate)
            .ToListAsync();
    }

    public async Task<StockAdjustment?>
        GetByIdAsync(Guid id)
    {
        return await _unit.StockAdjustments
            .GetQueryable()
            .Include(x => x.Warehouse)
            .Include(x => x.Details)
                .ThenInclude(x => x.Product)
            .FirstOrDefaultAsync(x =>
                x.Id == id &&
                !x.IsDeleted);
    }

    public async Task CreateAsync(
        StockAdjustmentDto model)
    {
        if (model.WarehouseId == Guid.Empty)
        {
            throw new InvalidOperationException(
                "Warehouse is required.");
        }

        if (model.Details == null ||
            model.Details.Count == 0)
        {
            throw new InvalidOperationException(
                "Adjustment must contain at least one product.");
        }

        var duplicateProducts =
            model.Details
                .GroupBy(x => x.ProductId)
                .Where(x => x.Count() > 1)
                .ToList();

        if (duplicateProducts.Any())
        {
            throw new InvalidOperationException(
                "The same product cannot be added more than once.");
        }

        var adjustment = new StockAdjustment
        {
            Id = Guid.NewGuid(),

            AdjustmentNumber =
                await GenerateAdjustmentNumberAsync(),

            AdjustmentDate =
                model.AdjustmentDate == default
                    ? DateTime.UtcNow
                    : model.AdjustmentDate,

            WarehouseId =
                model.WarehouseId,

            Status =
                StockAdjustmentStatus.Draft,

            Notes =
                model.Notes,

            CreatedDate =
                DateTime.UtcNow,

            IsDeleted =
                false
        };

        foreach (var item in model.Details)
        {
            if (item.ProductId == Guid.Empty)
            {
                throw new InvalidOperationException(
                    "Product is required.");
            }

            if (item.ActualQuantity < 0)
            {
                throw new InvalidOperationException(
                    "Actual quantity cannot be negative.");
            }

            var stock =
                await _unit.WarehouseStocks
                    .GetQueryable()
                    .FirstOrDefaultAsync(x =>
                        x.WarehouseId ==
                            model.WarehouseId &&
                        x.ProductId ==
                            item.ProductId &&
                        !x.IsDeleted);

            var systemQuantity =
                stock?.Quantity ?? 0;

            var unitCost =
                item.UnitCost > 0
                    ? item.UnitCost
                    : stock?.AverageCost ?? 0;

            adjustment.Details.Add(
                new StockAdjustmentDetail
                {
                    Id = Guid.NewGuid(),

                    StockAdjustmentId =
                        adjustment.Id,

                    ProductId =
                        item.ProductId,

                    SystemQuantity =
                        systemQuantity,

                    ActualQuantity =
                        item.ActualQuantity,

                    DifferenceQuantity =
                        item.ActualQuantity -
                        systemQuantity,

                    UnitCost =
                        unitCost,

                    CreatedDate =
                        DateTime.UtcNow,

                    IsDeleted =
                        false
                });
        }

        await _unit.StockAdjustments
            .AddAsync(adjustment);

        await _unit.SaveAsync();
    }

    public async Task PostAsync(Guid id)
    {
        var adjustment =
            await GetByIdAsync(id);

        if (adjustment == null)
        {
            throw new InvalidOperationException(
                "Adjustment not found.");
        }

        if (adjustment.Status !=
            StockAdjustmentStatus.Draft)
        {
            throw new InvalidOperationException(
                "Only draft adjustments can be posted.");
        }

        if (!adjustment.Details.Any())
        {
            throw new InvalidOperationException(
                "Adjustment has no details.");
        }

        await _unit.BeginTransactionAsync();

        try
        {
            foreach (var detail in adjustment.Details)
            {
                /*
                 * Important:
                 * Read the CURRENT stock again.
                 *
                 * The stock may have changed after
                 * the adjustment was created.
                 */

                var currentStock =
                    await _unit.WarehouseStocks
                        .GetQueryable()
                        .FirstOrDefaultAsync(x =>
                            x.WarehouseId ==
                                adjustment.WarehouseId &&
                            x.ProductId ==
                                detail.ProductId &&
                            !x.IsDeleted);

                var currentQuantity =
                    currentStock?.Quantity ?? 0;

                var difference =
                    detail.ActualQuantity -
                    currentQuantity;

                if (difference == 0)
                    continue;

                var cost =
                    detail.UnitCost;

                if (cost <= 0)
                {
                    cost =
                        currentStock?.AverageCost ?? 0;
                }

                if (difference > 0)
                {
                    await _inventoryService
                        .AddStockInternalAsync(
                            adjustment.WarehouseId,
                            detail.ProductId,
                            difference,
                            cost,
                            StockTransactionType.AdjustmentIn,
                            adjustment.Id,
                            adjustment.AdjustmentNumber,
                            adjustment.Notes);
                }
                else
                {
                    var quantityToRemove =
                        Math.Abs(difference);

                    if (currentQuantity <
                        quantityToRemove)
                    {
                        throw new InvalidOperationException(
                            "Adjustment quantity exceeds current stock.");
                    }

                    await _inventoryService
                        .RemoveStockInternalAsync(
                            adjustment.WarehouseId,
                            detail.ProductId,
                            quantityToRemove,
                            cost,
                            StockTransactionType.AdjustmentOut,
                            adjustment.Id,
                            adjustment.AdjustmentNumber,
                            adjustment.Notes);
                }

                detail.SystemQuantity =
                    currentQuantity;

                detail.DifferenceQuantity =
                    difference;
            }

            adjustment.Status =
                StockAdjustmentStatus.Posted;

            adjustment.ModifiedDate =
                DateTime.UtcNow;

            await _unit.CommitTransactionAsync();
        }
        catch
        {
            await _unit.RollbackTransactionAsync();

            throw;
        }
    }

    public async Task CancelAsync(Guid id)
    {
        var adjustment =
            await GetByIdAsync(id);

        if (adjustment == null)
        {
            throw new InvalidOperationException(
                "Adjustment not found.");
        }

        if (adjustment.Status !=
            StockAdjustmentStatus.Draft)
        {
            throw new InvalidOperationException(
                "Only draft adjustments can be cancelled.");
        }

        adjustment.Status =
            StockAdjustmentStatus.Cancelled;

        adjustment.ModifiedDate =
            DateTime.UtcNow;

        await _unit.SaveAsync();
    }

    private async Task<string>
        GenerateAdjustmentNumberAsync()
    {
        const string prefix = "ADJ-";

        var last =
            await _unit.StockAdjustments
                .GetQueryable()
                .OrderByDescending(
                    x => x.AdjustmentNumber)
                .Select(
                    x => x.AdjustmentNumber)
                .FirstOrDefaultAsync();

        if (string.IsNullOrWhiteSpace(last))
            return $"{prefix}000001";

        var number =
            last.Replace(prefix, "");

        if (!int.TryParse(
                number,
                out var value))
        {
            value = 0;
        }

        value++;

        return $"{prefix}{value:D6}";
    }
}
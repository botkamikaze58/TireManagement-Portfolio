using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using TireManagement.BLL.VModels.Inventory;
using TireManagement.DAL.Entities.Inventory;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.DAL.Repos.Abstraction;
namespace TireManagement.BLL.Services.Implementation;
public class StockTransferService(IUnitOfWork unit, IInventoryService inventory, IMapper mapper) : IStockTransferService
{
    public async Task<IEnumerable<StockTransferDto>> GetAllAsync()
    {
        var query = unit.StockTransfers.GetQueryable().Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.TransferDate);
        return await query.ProjectTo<StockTransferDto>(mapper.ConfigurationProvider).ToListAsync();
    }
    public async Task<StockTransferDto?> GetByIdAsync(Guid id)
    {
        var query = unit.StockTransfers.GetQueryable().Where(x => x.Id == id && !x.IsDeleted);
        return await query.ProjectTo<StockTransferDto>(mapper.ConfigurationProvider).FirstOrDefaultAsync();
    }
    public async Task CreateAsync(CreateStockTransferDto model)
    {
        await ValidateWarehousesAsync(model.FromWarehouseId, model.ToWarehouseId);
        if (model.TransferDate == default)
            throw new InvalidOperationException("Transfer date is required.");
        if (model.Details.Count == 0)
            throw new InvalidOperationException("Add at least one product.");
        if (model.Details.Select(x => x.ProductId).Distinct().Count() != model.Details.Count)
            throw new InvalidOperationException("Add each product only once.");
        var draft = mapper.Map<StockTransferDraftDetails>(model);
        draft.TransferNumber = "TRF-" + Guid.NewGuid().ToString("N")[..16].ToUpperInvariant();
        foreach (var line in draft.Details)
        {
            await ValidateProductAsync(line.ProductId, line.Quantity);
            var stock = await inventory.GetStockInfoAsync(model.FromWarehouseId, line.ProductId);
            EnsureAvailable(stock.AvailableQuantity, line.Quantity);
            line.UnitCost = stock.AverageCost;
        }
        var transfer = unit.StockTransfers.CreateTransfer(draft);
        await unit.StockTransfers.AddAsync(transfer);
        await unit.SaveAsync();
    }
    public async Task PostAsync(Guid id)
    {
        await unit.BeginTransactionAsync();
        try
        {
            var transfer = await unit.StockTransfers.GetWithDetailsAsync(id)
                ?? throw new InvalidOperationException("Transfer not found.");
            if (transfer.Status != StockTransferStatus.Draft)
                throw new InvalidOperationException("Only draft transfers can be posted.");
            await ValidateWarehousesAsync(transfer.FromWarehouseId, transfer.ToWarehouseId);
            if (transfer.Details.Count == 0 || transfer.Details.Select(x => x.ProductId).Distinct().Count() != transfer.Details.Count)
                throw new InvalidOperationException("Transfer must contain distinct product lines.");
            foreach (var line in transfer.Details)
            {
                await ValidateProductAsync(line.ProductId, line.Quantity);
                var stock = await inventory.GetStockInfoAsync(transfer.FromWarehouseId, line.ProductId);
                EnsureAvailable(stock.AvailableQuantity, line.Quantity);
                line.UnitCost = stock.AverageCost;
            }
            foreach (var line in transfer.Details)
            {
                await inventory.RemoveStockInternalAsync(transfer.FromWarehouseId, line.ProductId,
                    line.Quantity, line.UnitCost, StockTransactionType.TransferOut, transfer.Id,
                    transfer.TransferNumber, "Transfer to " + transfer.ToWarehouse.NameEn);
                await inventory.AddStockInternalAsync(transfer.ToWarehouseId, line.ProductId,
                    line.Quantity, line.UnitCost, StockTransactionType.TransferIn, transfer.Id,
                    transfer.TransferNumber, "Transfer from " + transfer.FromWarehouse.NameEn);
            }
            unit.StockTransfers.PostTransfer(transfer);
            await unit.CommitTransactionAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            await unit.RollbackTransactionAsync();
            throw new InvalidOperationException("Stock or transfer status changed. Reload and check the available quantity before posting again.");
        }
        catch
        {
            await unit.RollbackTransactionAsync();
            throw;
        }
    }
    public async Task CancelAsync(Guid id)
    {
        var transfer = await unit.StockTransfers.GetByIdAsync(id);
        if (transfer is null || transfer.IsDeleted)
            throw new InvalidOperationException("Transfer not found.");
        unit.StockTransfers.CancelTransfer(transfer);
        try { await unit.SaveAsync(); }
        catch (DbUpdateConcurrencyException)
        {
            throw new InvalidOperationException("Transfer status changed. Reload before trying again.");
        }
    }
    private async Task ValidateWarehousesAsync(Guid sourceId, Guid destinationId)
    {
        if (sourceId == destinationId)
            throw new InvalidOperationException("Choose two different warehouses.");
        foreach (var id in new[] { sourceId, destinationId })
        {
            if (!await unit.Warehouses.ExistsAsync(x => x.Id == id && x.IsActive && !x.IsDeleted))
                throw new InvalidOperationException("Select active source and destination warehouses.");
        }
    }
    private async Task ValidateProductAsync(Guid productId, decimal quantity)
    {
        if (quantity <= 0 || decimal.Round(quantity, 3) != quantity)
            throw new InvalidOperationException("Quantity must be positive with at most three decimal places.");
        if (!await unit.Products.ExistsAsync(x => x.Id == productId && x.IsActive && !x.IsDeleted))
            throw new InvalidOperationException("Select an active product.");
    }
    private static void EnsureAvailable(decimal available, decimal requested)
    {
        if (requested > available)
            throw new InvalidOperationException($"Insufficient stock. Available: {available:N3}; requested: {requested:N3}.");
    }
}

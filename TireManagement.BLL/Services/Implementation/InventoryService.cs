using Microsoft.EntityFrameworkCore;
using TireManagement.BLL.VModels.Inventory;
using TireManagement.DAL.Entities.Inventory;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

public class InventoryService : IInventoryService
{
    private readonly IUnitOfWork _unit;

    public InventoryService(IUnitOfWork unit)
    {
        _unit = unit;
    }


    public async Task<decimal> GetStockAsync(
        Guid warehouseId,
        Guid productId)
    {
        var stock =
            await _unit.WarehouseStocks
                .GetQueryable()
                .FirstOrDefaultAsync(x =>
                    x.WarehouseId == warehouseId &&
                    x.ProductId == productId &&
                    !x.IsDeleted);

        return stock?.Quantity ?? 0;
    }


    public async Task<decimal> GetAvailableStockAsync(
        Guid warehouseId,
        Guid productId)
    {
        var stock =
            await _unit.WarehouseStocks
                .GetQueryable()
                .FirstOrDefaultAsync(x =>
                    x.WarehouseId == warehouseId &&
                    x.ProductId == productId &&
                    !x.IsDeleted);

        if (stock == null)
            return 0;

        return stock.AvailableQuantity;
    }


    public async Task AddStockAsync(
        Guid warehouseId,
        Guid productId,
        decimal quantity,
        decimal unitCost,
        StockTransactionType transactionType,
        Guid? referenceId = null,
        string? referenceNumber = null,
        string? notes = null)
    {
        if (quantity <= 0)
            throw new InvalidOperationException(
                "Quantity must be greater than zero.");


        var stock =
            await GetOrCreateStockAsync(
                warehouseId,
                productId);


        var oldQuantity =
            stock.Quantity;

        var oldAverageCost =
            stock.AverageCost;


        var newQuantity =
            oldQuantity + quantity;


        decimal newAverageCost;


        if (oldQuantity <= 0)
        {
            newAverageCost = unitCost;
        }
        else
        {
            newAverageCost =
                (
                    (oldQuantity * oldAverageCost) +
                    (quantity * unitCost)
                )
                / newQuantity;
        }


        stock.Quantity =
            newQuantity;

        stock.AverageCost =
            newAverageCost;

        stock.LastCost =
            unitCost;

        stock.ModifiedDate =
            DateTime.UtcNow;


        var transaction =
            new StockTransaction
            {
                Id = Guid.NewGuid(),

                WarehouseId =
                    warehouseId,

                ProductId =
                    productId,

                TransactionType =
                    transactionType,

                Quantity =
                    quantity,

                BalanceAfter =
                    stock.Quantity,

                UnitCost =
                    unitCost,

                TotalCost =
                    quantity * unitCost,

                ReferenceId =
                    referenceId,

                ReferenceNumber =
                    referenceNumber,

                Notes =
                    notes,

                CreatedDate =
                    DateTime.UtcNow
            };


        await _unit.StockTransactions
            .AddAsync(transaction);

        await _unit.SaveAsync();
    }


    public async Task RemoveStockAsync(
        Guid warehouseId,
        Guid productId,
        decimal quantity,
        decimal unitCost,
        StockTransactionType transactionType,
        Guid? referenceId = null,
        string? referenceNumber = null,
        string? notes = null)
    {
        if (quantity <= 0)
            throw new InvalidOperationException(
                "Quantity must be greater than zero.");


        var stock =
            await _unit.WarehouseStocks
                .GetQueryable()
                .FirstOrDefaultAsync(x =>
                    x.WarehouseId == warehouseId &&
                    x.ProductId == productId &&
                    !x.IsDeleted);


        if (stock == null)
        {
            throw new InvalidOperationException(
                "Product does not exist in this warehouse.");
        }


        if (stock.AvailableQuantity < quantity)
        {
            throw new InvalidOperationException(
                "Insufficient stock.");
        }


        stock.Quantity -= quantity;

        stock.LastCost =
            unitCost;

        stock.ModifiedDate =
            DateTime.UtcNow;


        var transaction =
            new StockTransaction
            {
                Id = Guid.NewGuid(),

                WarehouseId =
                    warehouseId,

                ProductId =
                    productId,

                TransactionType =
                    transactionType,

                Quantity =
                    -quantity,

                BalanceAfter =
                    stock.Quantity,

                UnitCost =
                    unitCost,

                TotalCost =
                    quantity * unitCost,

                ReferenceId =
                    referenceId,

                ReferenceNumber =
                    referenceNumber,

                Notes =
                    notes,

                CreatedDate =
                    DateTime.UtcNow
            };


        await _unit.StockTransactions
            .AddAsync(transaction);

        await _unit.SaveAsync();
    }


    private async Task<WarehouseStock>
        GetOrCreateStockAsync(
            Guid warehouseId,
            Guid productId)
    {
        var stock =
            await _unit.WarehouseStocks
                .GetQueryable()
                .FirstOrDefaultAsync(x =>
                    x.WarehouseId == warehouseId &&
                    x.ProductId == productId);


        if (stock != null)
            return stock;


        stock = new WarehouseStock
        {
            Id = Guid.NewGuid(),

            WarehouseId =
                warehouseId,

            ProductId =
                productId,

            Quantity = 0,

            ReservedQuantity = 0,

            AverageCost = 0,

            LastCost = 0,

            CreatedDate =
                DateTime.UtcNow,

            IsDeleted = false
        };


        await _unit.WarehouseStocks
            .AddAsync(stock);


        return stock;
    }

    public async Task<IEnumerable<StockInquiryDto>>
    GetStockInquiryAsync(
        Guid? warehouseId = null,
        Guid? productId = null)
    {
        var query =
            _unit.WarehouseStocks
                .GetQueryable()
                .Include(x => x.Warehouse)
                .Include(x => x.Product)
                .Where(x => !x.IsDeleted)
                .AsQueryable();


        if (warehouseId.HasValue)
        {
            query = query.Where(x =>
                x.WarehouseId ==
                warehouseId.Value);
        }


        if (productId.HasValue)
        {
            query = query.Where(x =>
                x.ProductId ==
                productId.Value);
        }


        return await query
            .Select(x => new StockInquiryDto
            {
                WarehouseId =
                    x.WarehouseId,

                WarehouseNameAr =
                    x.Warehouse.NameAr,

                WarehouseNameEn =
                    x.Warehouse.NameEn,


                ProductId =
                    x.ProductId,

                ProductCode =
                    x.Product.Code,

                Barcode =
                    null,

                ProductNameAr =
                    x.Product.NameAr,

                ProductNameEn =
                    x.Product.NameEn,

                TireSize =
                    null,


                Quantity =
                    x.Quantity,

                ReservedQuantity =
                    x.ReservedQuantity,

                AvailableQuantity =
                    x.Quantity -
                    x.ReservedQuantity,


                AverageCost =
                    x.AverageCost,

                LastCost =
                    x.LastCost
            })
            .OrderBy(x => x.WarehouseNameEn)
            .ThenBy(x => x.ProductCode)
            .ToListAsync();
    }

    public async Task<IEnumerable<StockCardDto>>
    GetStockCardAsync(
        Guid warehouseId,
        Guid productId)
    {
        return await _unit.StockTransactions
            .GetQueryable()
            .Where(x =>
                x.WarehouseId == warehouseId &&
                x.ProductId == productId)
            .OrderBy(x => x.CreatedDate).ThenBy(x => x.Id)
            .Select(x => new StockCardDto
            {
                ReferenceId = x.ReferenceId,
                Date =
                    x.CreatedDate,

                TransactionType =
                    x.TransactionType,

                ReferenceNumber =
                    x.ReferenceNumber,

                Quantity =
                    x.Quantity,

                Balance =
                    x.BalanceAfter,

                UnitCost =
                    x.UnitCost,

                TotalCost =
                    x.TotalCost,

                Notes =
                    x.Notes
            })
            .ToListAsync();
    }

    public async Task AddStockInternalAsync(
        Guid warehouseId,
        Guid productId,
        decimal quantity,
        decimal unitCost,
        StockTransactionType transactionType,
        Guid? referenceId = null,
        string? referenceNumber = null,
        string? notes = null)
    {
        if (quantity <= 0)
            throw new InvalidOperationException("Quantity must be greater than zero.");

        var stock = await GetOrCreateStockAsync(warehouseId, productId);

        var oldQuantity = stock.Quantity;
        var oldAverageCost = stock.AverageCost;
        var newQuantity = oldQuantity + quantity;

        decimal newAverageCost;
        if (oldQuantity <= 0)
        {
            newAverageCost = unitCost;
        }
        else
        {
            newAverageCost = ((oldQuantity * oldAverageCost) + (quantity * unitCost)) / newQuantity;
        }

        stock.Quantity = newQuantity;
        stock.AverageCost = newAverageCost;
        stock.LastCost = unitCost;
        stock.ModifiedDate = DateTime.UtcNow;

        var transaction = new StockTransaction
        {
            Id = Guid.NewGuid(),
            WarehouseId = warehouseId,
            ProductId = productId,
            TransactionType = transactionType,
            Quantity = quantity,
            BalanceAfter = stock.Quantity,
            UnitCost = unitCost,
            TotalCost = quantity * unitCost,
            ReferenceId = referenceId,
            ReferenceNumber = referenceNumber,
            Notes = notes,
            CreatedDate = DateTime.UtcNow
        };

        await _unit.StockTransactions.AddAsync(transaction);
    }

    public async Task RemoveStockInternalAsync(
        Guid warehouseId,
        Guid productId,
        decimal quantity,
        decimal unitCost,
        StockTransactionType transactionType,
        Guid? referenceId = null,
        string? referenceNumber = null,
        string? notes = null)
    {
        if (quantity <= 0)
            throw new InvalidOperationException("Quantity must be greater than zero.");

        var stock = await _unit.WarehouseStocks
            .GetQueryable()
            .FirstOrDefaultAsync(x =>
                x.WarehouseId == warehouseId &&
                x.ProductId == productId &&
                !x.IsDeleted);

        if (stock == null)
        {
            throw new InvalidOperationException("Product does not exist in this warehouse.");
        }

        if (stock.AvailableQuantity < quantity)
        {
            throw new InvalidOperationException("Insufficient stock.");
        }

        stock.Quantity -= quantity;
        stock.LastCost = unitCost;
        stock.ModifiedDate = DateTime.UtcNow;

        var transaction = new StockTransaction
        {
            Id = Guid.NewGuid(),
            WarehouseId = warehouseId,
            ProductId = productId,
            TransactionType = transactionType,
            Quantity = -quantity,
            BalanceAfter = stock.Quantity,
            UnitCost = unitCost,
            TotalCost = quantity * unitCost,
            ReferenceId = referenceId,
            ReferenceNumber = referenceNumber,
            Notes = notes,
            CreatedDate = DateTime.UtcNow
        };

        await _unit.StockTransactions.AddAsync(transaction);
    }

    public async Task<StockInfoDto>
    GetStockInfoAsync(
        Guid warehouseId,
        Guid productId)
    {
        var stock =
            await _unit.WarehouseStocks
                .GetQueryable()
                .FirstOrDefaultAsync(x =>
                    x.WarehouseId == warehouseId &&
                    x.ProductId == productId &&
                    !x.IsDeleted);

        if (stock == null)
        {
            return new StockInfoDto();
        }

        return new StockInfoDto
        {
            Quantity =
                stock.Quantity,

            ReservedQuantity =
                stock.ReservedQuantity,

            AvailableQuantity =
                stock.Quantity -
                stock.ReservedQuantity,

            AverageCost =
                stock.AverageCost,

            LastCost =
                stock.LastCost
        };
    }
}

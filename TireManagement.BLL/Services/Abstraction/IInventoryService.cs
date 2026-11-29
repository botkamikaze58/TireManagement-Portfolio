using TireManagement.BLL.VModels.Inventory;

namespace TireManagement.BLL.Services.Abstraction;

public interface IInventoryService
{
    Task<decimal> GetStockAsync(
        Guid warehouseId,
        Guid productId);

    Task<decimal> GetAvailableStockAsync(
        Guid warehouseId,
        Guid productId);

    Task AddStockAsync(
        Guid warehouseId,
        Guid productId,
        decimal quantity,
        decimal unitCost,
        StockTransactionType transactionType,
        Guid? referenceId = null,
        string? referenceNumber = null,
        string? notes = null);

    Task RemoveStockAsync(
        Guid warehouseId,
        Guid productId,
        decimal quantity,
        decimal unitCost,
        StockTransactionType transactionType,
        Guid? referenceId = null,
        string? referenceNumber = null,
        string? notes = null);

    Task<StockInfoDto> GetStockInfoAsync(Guid warehouseId,Guid productId);

    Task<IEnumerable<StockInquiryDto>> GetStockInquiryAsync(
    Guid? warehouseId = null,
    Guid? productId = null);

    Task<IEnumerable<StockCardDto>> GetStockCardAsync(
        Guid warehouseId,
        Guid productId);

    Task AddStockInternalAsync(
    Guid warehouseId,
    Guid productId,
    decimal quantity,
    decimal unitCost,
    StockTransactionType transactionType,
    Guid? referenceId = null,
    string? referenceNumber = null,
    string? notes = null);

    Task RemoveStockInternalAsync(
        Guid warehouseId,
        Guid productId,
        decimal quantity,
        decimal unitCost,
        StockTransactionType transactionType,
        Guid? referenceId = null,
        string? referenceNumber = null,
        string? notes = null);
}
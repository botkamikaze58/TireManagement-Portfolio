using TireManagement.BLL.VModels.Purchasing;

namespace TireManagement.BLL.Services.Abstraction;

public interface IPurchaseInvoiceService
{
    Task<Dictionary<Guid, decimal>> GetLatestPurchaseCostsAsync(IEnumerable<Guid> productIds);
    Task<IEnumerable<PurchaseInvoiceDto>>
        GetAllAsync();

    Task<PurchaseInvoiceDto?>
        GetByIdAsync(Guid id);

    Task<Guid> CreateDraftAsync(PurchaseInvoiceCreateDto createDto);

    Task UpdateDraftAsync(PurchaseInvoiceUpdateDto updateDto);

    Task PostAsync(Guid id);

    Task CancelAsync(Guid id);
}

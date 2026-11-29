using TireManagement.BLL.VModels.Purchasing;

namespace TireManagement.BLL.Services.Abstraction;

public interface IGoodsReceivedNoteService
{
    Task<List<GoodsReceivedNoteDto>> GetAllAsync(Guid? purchaseInvoiceId = null);
    Task<GoodsReceivedNoteDto?> GetByIdAsync(Guid id);
    Task<Guid> CreateAsync(GoodsReceivedNoteCreateDto model);
    Task UpdateAsync(GoodsReceivedNoteUpdateDto model);
    Task ConfirmAsync(Guid id);
    Task DeleteAsync(Guid id);
}

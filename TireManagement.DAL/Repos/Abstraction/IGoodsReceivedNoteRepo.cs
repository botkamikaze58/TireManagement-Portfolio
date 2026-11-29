using TireManagement.DAL.Entities.Purchasing;

namespace TireManagement.DAL.Repos.Abstraction;

public interface IGoodsReceivedNoteRepo : IGenericRepository<GoodsReceivedNote>
{
    GoodsReceivedNote Create(GoodsReceivedNoteDetails details, string number);
    void UpdateDraft(GoodsReceivedNote note, GoodsReceivedNoteDetails details);
    void Confirm(GoodsReceivedNote note);
    void DeleteDraft(GoodsReceivedNote note);
    Task<GoodsReceivedNote?> GetWithLinesAsync(Guid id);
}

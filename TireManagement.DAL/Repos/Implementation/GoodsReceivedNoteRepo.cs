using Microsoft.EntityFrameworkCore;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Purchasing;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.DAL.Repos.Implementation;

public class GoodsReceivedNoteRepo : GenericRepository<GoodsReceivedNote>, IGoodsReceivedNoteRepo
{
    private readonly ApplicationDbContext _context;

    public GoodsReceivedNoteRepo(ApplicationDbContext context) : base(context)
    {
        _context = context;
    }

    public GoodsReceivedNote Create(GoodsReceivedNoteDetails details, string number)
    {
        var note = new GoodsReceivedNote();
        note.Create(details, number);
        return note;
    }

    public void UpdateDraft(GoodsReceivedNote note, GoodsReceivedNoteDetails details)
    {
        note.Update(details);
        foreach (var line in note.Lines) _context.Entry(line).State = EntityState.Added;
    }

    public void Confirm(GoodsReceivedNote note) => note.Confirm();
    public void DeleteDraft(GoodsReceivedNote note) => note.Delete();
    public Task<GoodsReceivedNote?> GetWithLinesAsync(Guid id) => _dbSet.Include(note => note.Lines).FirstOrDefaultAsync(note => note.Id == id && !note.IsDeleted);
}

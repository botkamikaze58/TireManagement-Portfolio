using TireManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Purchasing;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.DAL.Repos.Implementation
{
    public class PurchaseInvoiceRepo : GenericRepository<PurchaseInvoice>, IPurchaseInvoiceRepo
    {
        private readonly ApplicationDbContext _context;
        public void RecordPayment(PurchaseInvoice invoice, decimal amount)
        {
            invoice.RecordPayment(amount);
        }

        public void ReversePayment(PurchaseInvoice invoice, decimal amount)
        {
            invoice.ReversePayment(amount);
        }

        public PurchaseInvoiceRepo(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public PurchaseInvoice CreateDraft(PurchaseInvoiceDraftDetails draftDetails)
        {
            var invoice = new PurchaseInvoice();
            invoice.CreateDraft(draftDetails);
            return invoice;
        }

        public void UpdateDraft(PurchaseInvoice invoice, PurchaseInvoiceDraftDetails draftDetails)
        {
            invoice.UpdateDraft(draftDetails);

            // Replacement lines have new GUIDs but do not exist in the database yet.
            foreach (var detail in invoice.Details)
            {
                _context.Entry(detail).State = EntityState.Added;
            }
        }

        public void PostInvoice(PurchaseInvoice invoice)
        {
            invoice.Post();
        }

        public void ReceiveLine(PurchaseInvoiceDetail line, decimal quantity) => line.Receive(quantity);

        public void CancelInvoice(PurchaseInvoice invoice)
        {
            invoice.Cancel();
        }

        public async Task<PurchaseInvoice?> GetWithDetailsAsync(Guid id)
        {
            return await _dbSet
                .Include(i => i.Supplier)
                .Include(i => i.Warehouse)
                .Include(i => i.Currency)
                .Include(i => i.Details)
                    .ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(i => i.Id == id && !i.IsDeleted);
        }
    }
}

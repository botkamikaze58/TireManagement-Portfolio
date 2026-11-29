using TireManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Sales;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.DAL.Repos.Implementation
{
    public class SalesInvoiceRepo : GenericRepository<SalesInvoice>, ISalesInvoiceRepo
    {
        private readonly ApplicationDbContext _context;
        public void RecordPayment(SalesInvoice invoice, decimal amount)
        {
            invoice.RecordPayment(amount);
        }

        public void ReversePayment(SalesInvoice invoice, decimal amount)
        {
            invoice.ReversePayment(amount);
        }
        public SalesInvoiceRepo(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public SalesInvoice CreateDraft(SalesInvoiceDraftDetails draftDetails)
        {
            var invoice = new SalesInvoice();
            invoice.CreateDraft(draftDetails);
            return invoice;
        }

        public void UpdateDraft(SalesInvoice invoice, SalesInvoiceDraftDetails draftDetails)
        {
            invoice.UpdateDraft(draftDetails);
            foreach (var line in invoice.Details)
            {
                _context.Entry(line).State = EntityState.Added;
            }
        }

        public void DeleteDraft(SalesInvoice invoice)
        {
            invoice.Delete();
        }

        public async Task<SalesInvoice?> GetWithDetailsAsync(Guid id)
        {
            return await _dbSet
                .Include(i => i.Customer)
                .Include(i => i.Warehouse)
                .Include(i => i.Currency)
                .Include(i => i.Details)
                    .ThenInclude(d => d.Product)
                .FirstOrDefaultAsync(i => i.Id == id && !i.IsDeleted);
        }
    }
}

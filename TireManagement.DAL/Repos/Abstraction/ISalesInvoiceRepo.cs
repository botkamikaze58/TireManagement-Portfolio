using TireManagement.DAL.Entities;
using System;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.Sales;

namespace TireManagement.DAL.Repos.Abstraction
{
    public interface ISalesInvoiceRepo : IGenericRepository<SalesInvoice>
    {
        SalesInvoice CreateDraft(SalesInvoiceDraftDetails draftDetails);
        void RecordPayment(SalesInvoice invoice, decimal amount);
        void ReversePayment(SalesInvoice invoice, decimal amount);
        void UpdateDraft(SalesInvoice invoice, SalesInvoiceDraftDetails draftDetails);
        void DeleteDraft(SalesInvoice invoice);
        Task<SalesInvoice?> GetWithDetailsAsync(Guid id);
    }
}

using TireManagement.DAL.Entities;
using System;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.Purchasing;

namespace TireManagement.DAL.Repos.Abstraction
{
    public interface IPurchaseInvoiceRepo : IGenericRepository<PurchaseInvoice>
    {
        PurchaseInvoice CreateDraft(PurchaseInvoiceDraftDetails draftDetails);
        void RecordPayment(PurchaseInvoice invoice, decimal amount);
        void ReversePayment(PurchaseInvoice invoice, decimal amount);
        void UpdateDraft(PurchaseInvoice invoice, PurchaseInvoiceDraftDetails draftDetails);
        void PostInvoice(PurchaseInvoice invoice);
        void ReceiveLine(PurchaseInvoiceDetail line, decimal quantity);
        void CancelInvoice(PurchaseInvoice invoice);
        Task<PurchaseInvoice?> GetWithDetailsAsync(Guid id);
    }
}

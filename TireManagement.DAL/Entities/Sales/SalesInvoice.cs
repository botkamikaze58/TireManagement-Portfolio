using System;
using System.Collections.Generic;
using TireManagement.DAL.Entities.Base;
using TireManagement.DAL.Entities.Inventory;

namespace TireManagement.DAL.Entities.Sales
{
    public class SalesInvoice : BaseAuditableEntity
    {
        public void RecordPayment(decimal amount)
        {
            if (IsDeleted || Status != SalesInvoiceStatus.Posted || amount <= 0 ||
                amount > GrandTotal - PaidAmount)
            {
                throw new InvalidOperationException("Payment must be positive and within the unpaid amount of a posted invoice.");
            }

            PaidAmount += amount;
            BalanceAmount = GrandTotal - PaidAmount;
        }

        public void ReversePayment(decimal amount)
        {
            if (IsDeleted || Status != SalesInvoiceStatus.Posted || amount <= 0 || amount > PaidAmount)
            {
                throw new InvalidOperationException("The linked invoice cannot reverse this payment.");
            }

            PaidAmount -= amount;
            BalanceAmount = GrandTotal - PaidAmount;
        }
        public bool IsProforma { get; set; }

    public decimal TaxPercent { get; set; }

        public void CreateDraft(SalesInvoiceDraftDetails draftDetails)
        {
            ApplyDraftDetails(draftDetails);
            Status = SalesInvoiceStatus.Draft;
            IsDeleted = false;
        }

        public void UpdateDraft(SalesInvoiceDraftDetails draftDetails)
        {
            EnsureInvoiceIsDraft();
            ApplyDraftDetails(draftDetails);
        }

        public void Delete()
        {
            EnsureInvoiceIsDraft();
            IsDeleted = true;
        }

        private void EnsureInvoiceIsDraft()
        {
            if (IsDeleted || Status != SalesInvoiceStatus.Draft)
                throw new InvalidOperationException("Only active draft invoices can be changed or deleted.");
        }

        private void ApplyDraftDetails(SalesInvoiceDraftDetails draftDetails)
        {
            ArgumentNullException.ThrowIfNull(draftDetails);

            if (string.IsNullOrWhiteSpace(draftDetails.InvoiceNumber))
                throw new InvalidOperationException("Invoice number is required.");
            if (draftDetails.InvoiceDate == default)
                throw new InvalidOperationException("Invoice date is required.");
            if (draftDetails.CompanyId == Guid.Empty || draftDetails.WarehouseId == Guid.Empty ||
                draftDetails.CustomerId == Guid.Empty || draftDetails.CurrencyId == Guid.Empty)
                throw new InvalidOperationException("Company, warehouse, customer and currency are required.");
            if (draftDetails.Details == null || draftDetails.Details.Count == 0)
                throw new InvalidOperationException("Invoice must contain at least one product.");

            var invoiceLines = draftDetails.Details.ToList();
            foreach (var line in invoiceLines)
            {
                line.WarehouseId ??= draftDetails.WarehouseId;
                if (line.WarehouseId == Guid.Empty)
                    throw new InvalidOperationException("Select a warehouse for each product.");
                if (line.ProductId == Guid.Empty || line.Quantity <= 0 || line.UnitPrice < 0)
                    throw new InvalidOperationException("Invoice line contains invalid product, quantity, price or tax.");
            }

            if (draftDetails.TaxPercent < 0 || draftDetails.TaxPercent > 100)
                throw new InvalidOperationException("Invoice tax percentage must be between 0 and 100.");

            var subTotal = invoiceLines.Sum(line => Math.Round(line.Quantity * line.UnitPrice, 2, MidpointRounding.AwayFromZero));
            var taxAmount = Math.Round(subTotal * draftDetails.TaxPercent / 100, 2, MidpointRounding.AwayFromZero);
            var grandTotal = Math.Round(subTotal + taxAmount, 2);
            if (draftDetails.PaidAmount < 0 || draftDetails.PaidAmount > grandTotal)
                throw new InvalidOperationException("Paid amount must be between zero and the invoice total.");

            if (draftDetails.IsProforma && draftDetails.PaidAmount != 0)
                throw new InvalidOperationException("A proforma invoice cannot record a payment. Set paid amount to zero.");

            InvoiceNumber = draftDetails.InvoiceNumber.Trim();
            IsProforma = draftDetails.IsProforma;
            InvoiceDate = draftDetails.InvoiceDate;
            CompanyId = draftDetails.CompanyId;
            WarehouseId = draftDetails.WarehouseId;
            CustomerId = draftDetails.CustomerId;
            CurrencyId = draftDetails.CurrencyId;
            PaymentMethod = draftDetails.PaymentMethod;
            WarrantyTerms = draftDetails.WarrantyTerms?.Trim();
            Notes = draftDetails.Notes;
            SubTotal = subTotal;
            DiscountAmount = 0;
            TaxPercent = draftDetails.TaxPercent;
            TaxAmount = taxAmount;
            GrandTotal = grandTotal;
            PaidAmount = draftDetails.PaidAmount;
            BalanceAmount = grandTotal - PaidAmount;

            Details.Clear();
            foreach (var line in invoiceLines)
            {
                line.DiscountAmount = 0;
                // Tax belongs to the invoice; legacy line tax fields stay zero for new edits.
                line.TaxPercent = 0;
                line.TaxAmount = 0;
                line.Total = Math.Round(line.Quantity * line.UnitPrice, 2, MidpointRounding.AwayFromZero);
                Details.Add(line);
            }
        }

        public string InvoiceNumber { get; set; } = string.Empty;

        public DateTime InvoiceDate { get; set; }

        public Guid CompanyId { get; set; }

        public Guid WarehouseId { get; set; }

        public Guid CustomerId { get; set; }

        public Guid CurrencyId { get; set; }

        public decimal ExchangeRate { get; set; } = 1;

        public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;

        public decimal SubTotal { get; set; }

        public decimal DiscountAmount { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal GrandTotal { get; set; }

        public decimal PaidAmount { get; set; }

        public decimal BalanceAmount { get; set; }

        public SalesInvoiceStatus Status { get; set; } = SalesInvoiceStatus.Draft;

        public string? WarrantyTerms { get; set; }

    public string? Notes { get; set; }

        // Navigation Properties
        public virtual Company Company { get; set; } = null!;

        public virtual Warehouse Warehouse { get; set; } = null!;

        public virtual Customer Customer { get; set; } = null!;

        public virtual Currency Currency { get; set; } = null!;

        public virtual ICollection<SalesInvoiceDetail> Details { get; set; } = new List<SalesInvoiceDetail>();
    }
}

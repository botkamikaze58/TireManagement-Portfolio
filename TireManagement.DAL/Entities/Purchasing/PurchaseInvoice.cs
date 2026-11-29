using TireManagement.DAL.Entities.Base;
using TireManagement.DAL.Entities.Inventory;

namespace TireManagement.DAL.Entities.Purchasing;

public class PurchaseInvoice : BaseAuditableEntity
{
    public void RecordPayment(decimal amount)
    {
        if (IsDeleted || Status != PurchaseInvoiceStatus.Posted || amount <= 0 ||
            amount > GrandTotal - PaidAmount)
        {
            throw new InvalidOperationException("Payment must be positive and within the unpaid amount of a posted invoice.");
        }

        PaidAmount += amount;
        BalanceAmount = GrandTotal - PaidAmount;
    }

    public void ReversePayment(decimal amount)
    {
        if (IsDeleted || Status != PurchaseInvoiceStatus.Posted || amount <= 0 || amount > PaidAmount)
        {
            throw new InvalidOperationException("The linked invoice cannot reverse this payment.");
        }

        PaidAmount -= amount;
        BalanceAmount = GrandTotal - PaidAmount;
    }
    public void CreateDraft(PurchaseInvoiceDraftDetails draftDetails)
    {
        Status = PurchaseInvoiceStatus.Draft;
        ApplyDraftDetails(draftDetails);

        PaidAmount = 0;
        IsDeleted = false;
    }

    public void UpdateDraft(PurchaseInvoiceDraftDetails draftDetails)
    {
        EnsureInvoiceIsDraft();
        ApplyDraftDetails(draftDetails);
    }

    public void Post()
    {
        EnsureInvoiceIsDraft();

        if (Details.Count == 0)
        {
            throw new InvalidOperationException(
                "Invoice must contain at least one product before it can be posted.");
        }

        Status = PurchaseInvoiceStatus.Posted;
    }

    public void Cancel()
    {
        if (Status == PurchaseInvoiceStatus.Cancelled)
        {
            throw new InvalidOperationException("Invoice is already cancelled.");
        }

        if (Status == PurchaseInvoiceStatus.Posted)
        {
            throw new InvalidOperationException(
                "A posted invoice cannot be cancelled until its stock and supplier transactions are reversed.");
        }

        Status = PurchaseInvoiceStatus.Cancelled;
    }

    private void ApplyDraftDetails(PurchaseInvoiceDraftDetails draftDetails)
    {
        ArgumentNullException.ThrowIfNull(draftDetails);

        if (string.IsNullOrWhiteSpace(draftDetails.InvoiceNumber))
        {
            throw new InvalidOperationException("Invoice number is required.");
        }

        if (draftDetails.InvoiceDate == default)
        {
            throw new InvalidOperationException("Invoice date is required.");
        }

        if (draftDetails.CompanyId == Guid.Empty)
        {
            throw new InvalidOperationException("Company is required.");
        }

        if (draftDetails.WarehouseId == Guid.Empty)
        {
            throw new InvalidOperationException("Warehouse is required.");
        }

        if (draftDetails.SupplierId == Guid.Empty)
        {
            throw new InvalidOperationException("Supplier is required.");
        }

        if (draftDetails.CurrencyId == Guid.Empty)
        {
            throw new InvalidOperationException("Currency is required.");
        }

        if (draftDetails.ExchangeRate.HasValue && draftDetails.ExchangeRate <= 0)
        {
            throw new InvalidOperationException("Exchange rate must be greater than zero.");
        }

        if (draftDetails.Details == null || draftDetails.Details.Count == 0)
        {
            throw new InvalidOperationException("Invoice must contain at least one product.");
        }

        if (draftDetails.FreightCharges < 0 || draftDetails.AcdCharges < 0)
            throw new InvalidOperationException("Shipping charges cannot be negative.");
        if (draftDetails.ShippingDate.HasValue && draftDetails.EstimatedArrivalDate < draftDetails.ShippingDate)
            throw new InvalidOperationException("Estimated arrival cannot be before the shipping date.");

        var invoiceLines = draftDetails.Details.ToList();
        var subTotal = invoiceLines.Sum(detail => detail.Total);

        InvoiceNumber = draftDetails.InvoiceNumber.Trim();
        InvoiceDate = draftDetails.InvoiceDate;
        CompanyId = draftDetails.CompanyId;
        WarehouseId = draftDetails.WarehouseId;
        SupplierId = draftDetails.SupplierId;
        CurrencyId = draftDetails.CurrencyId;
        ExchangeRate = draftDetails.ExchangeRate;
        SubTotal = Math.Round(subTotal, 2);
        FreightCharges = draftDetails.FreightCharges.HasValue ? Math.Round(draftDetails.FreightCharges.Value, 2) : null;
        AcdCharges = draftDetails.AcdCharges.HasValue ? Math.Round(draftDetails.AcdCharges.Value, 2) : null;
        ShippingDate = draftDetails.ShippingDate?.Date;
        EstimatedArrivalDate = draftDetails.EstimatedArrivalDate?.Date;
        ShipperId = draftDetails.ShipperId;
        GrandTotal = SubTotal + (FreightCharges ?? 0) + (AcdCharges ?? 0);
        BalanceAmount = GrandTotal - PaidAmount;

        Details.Clear();
        foreach (var detail in invoiceLines)
        {
            Details.Add(detail);
        }
    }

    private void EnsureInvoiceIsDraft()
    {
        if (Status != PurchaseInvoiceStatus.Draft)
        {
            throw new InvalidOperationException(
                "Only draft invoices can be changed or posted.");
        }
    }

    public string InvoiceNumber { get; set; } = string.Empty;

    public DateTime InvoiceDate { get; set; }

    public Guid CompanyId { get; set; }

    public Guid WarehouseId { get; set; }

    public Guid SupplierId { get; set; }

    public Guid CurrencyId { get; set; }

    public decimal? FreightCharges { get; set; }
    public decimal? AcdCharges { get; set; }
    public DateTime? ShippingDate { get; set; }
    public DateTime? EstimatedArrivalDate { get; set; }
    public Guid? ShipperId { get; set; }

    public decimal? ExchangeRate { get; set; }

    public decimal SubTotal { get; set; }

    public decimal GrandTotal { get; set; }

    public decimal PaidAmount { get; set; }

    public decimal BalanceAmount { get; set; }

    public PurchaseInvoiceStatus Status { get; set; }

    public virtual TireManagement.DAL.Entities.Shipping.Shipper? Shipper { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual Warehouse Warehouse { get; set; } = null!;

    public virtual Supplier Supplier { get; set; } = null!;

    public virtual Currency Currency { get; set; } = null!;

    public virtual ICollection<PurchaseInvoiceDetail> Details
    { get; set; } = new List<PurchaseInvoiceDetail>();
}


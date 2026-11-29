using System.ComponentModel.DataAnnotations.Schema;
using TireManagement.DAL.Entities.Base;

namespace TireManagement.DAL.Entities.Finance;

public class Transaction : BaseAuditableEntity
{
    private readonly List<TransactionLine> _lines = new();

    public Transaction()
    {
    }

    public string Number { get; private set; } = string.Empty;
    public Guid? CustomerId { get; private set; }
    public TireManagement.DAL.Entities.Customer? Customer { get; private set; }
    public Guid? SupplierId { get; private set; }
    public TireManagement.DAL.Entities.Supplier? Supplier { get; private set; }
    public Guid? SalesInvoiceId { get; private set; }
    public TireManagement.DAL.Entities.Sales.SalesInvoice? SalesInvoice { get; private set; }
    public Guid? PurchaseInvoiceId { get; private set; }
    public TireManagement.DAL.Entities.Purchasing.PurchaseInvoice? PurchaseInvoice { get; private set; }
    public DateTime EntryDate { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public string? ReferenceNumber { get; private set; }
    public TransactionStatus Status { get; private set; } = TransactionStatus.Draft;
    public DateTime? ConfirmedAt { get; private set; }
    public DateTime? CancelledAt { get; private set; }

    // A reversal is a separate transaction linked to the original payment.
    public Guid? ReversesTransactionId { get; private set; }
    public Transaction? ReversesTransaction { get; private set; }
    public string? ReversalReason { get; private set; }

    // Company is supplied by the service, never selected on a finance form.
    public Guid CompanyId { get; private set; }
    public Company Company { get; private set; } = null!;

    // All amounts in one transaction use this currency. No exchange conversion yet.
    public Guid CurrencyId { get; private set; }
    public Currency Currency { get; private set; } = null!;

    public IReadOnlyCollection<TransactionLine> Lines => _lines.AsReadOnly();
    [NotMapped]
    public decimal TotalDebit => _lines.Sum(line => line.Debit);
    [NotMapped]
    public decimal TotalCredit => _lines.Sum(line => line.Credit);

    public void Create(TransactionDetails details, Guid companyId, string number)
    {
        if (CompanyId != Guid.Empty || IsDeleted)
            throw new InvalidOperationException("This transaction has already been created.");
        if (companyId == Guid.Empty)
            throw new InvalidOperationException("Company setup is required.");
        if (string.IsNullOrWhiteSpace(number) || number.Trim().Length > 50)
            throw new InvalidOperationException("A transaction number of up to 50 characters is required.");

        ApplyDetails(details);
        CompanyId = companyId;
        Number = number.Trim();
    }

    public void Update(TransactionDetails details)
    {
        EnsureDraft();
        ApplyDetails(details);
    }

    internal void CreatePaymentReversal(Transaction original, string reason, string number)
    {
        if (original.Status != TransactionStatus.Confirmed || original.IsDeleted ||
            original.ReversesTransactionId.HasValue ||
            original.CustomerId.HasValue == original.SupplierId.HasValue)
        {
            throw new InvalidOperationException("Only a confirmed customer or supplier payment can be reversed.");
        }

        if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length > 500)
        {
            throw new InvalidOperationException("Enter a reversal reason of up to 500 characters.");
        }

        var details = new TransactionDetails
        {
            EntryDate = DateTime.Today,
            CurrencyId = original.CurrencyId,
            CustomerId = original.CustomerId,
            SupplierId = original.SupplierId,
            SalesInvoiceId = original.SalesInvoiceId,
            PurchaseInvoiceId = original.PurchaseInvoiceId,
            Description = $"Reversal of {original.Number}",
            ReferenceNumber = original.Number
        };

        foreach (var line in original.Lines)
        {
            details.Lines.Add(new TransactionLineDetails
            {
                AccountId = line.AccountId,
                Debit = line.Credit,
                Credit = line.Debit
            });
        }

        Create(details, original.CompanyId, number);
        ReversesTransactionId = original.Id;
        ReversalReason = reason.Trim();
        Confirm();
    }

    public void Confirm()
    {
        EnsureDraft();
        if (_lines.Count < 2 || TotalDebit <= 0 || TotalDebit != TotalCredit)
            throw new InvalidOperationException("Confirmation requires at least two lines and equal positive debit and credit totals.");
        if (_lines.Select(line => line.AccountId).Distinct().Count() < 2)
            throw new InvalidOperationException("Confirmation requires at least two different accounts.");

        // The service validates current accounts, currency and available funds
        // inside a database transaction before calling this method.
        Status = TransactionStatus.Confirmed;
        ConfirmedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        EnsureDraft();
        Status = TransactionStatus.Cancelled;
        CancelledAt = DateTime.UtcNow;
    }

    public void Delete()
    {
        EnsureDraft();
        IsDeleted = true;
    }

    private void EnsureDraft()
    {
        if (CompanyId == Guid.Empty || IsDeleted || Status != TransactionStatus.Draft)
            throw new InvalidOperationException("Only existing draft transactions can be changed, confirmed, cancelled or deleted. Confirmed entries require a reversal.");
    }

    private void ApplyDetails(TransactionDetails details)
    {
        ArgumentNullException.ThrowIfNull(details);
        if ((details.CustomerId.HasValue && details.SupplierId.HasValue) ||
            (details.SalesInvoiceId.HasValue && !details.CustomerId.HasValue) ||
            (details.PurchaseInvoiceId.HasValue && !details.SupplierId.HasValue))
        {
            throw new InvalidOperationException("Select either a customer or a supplier and a matching invoice.");
        }
        if (details.EntryDate == default)
            throw new InvalidOperationException("Entry date is required.");
        if (details.CurrencyId == Guid.Empty)
            throw new InvalidOperationException("Transaction currency is required.");
        if (string.IsNullOrWhiteSpace(details.Description) || details.Description.Length > 500)
            throw new InvalidOperationException("Enter a description of up to 500 characters.");
        if (details.ReferenceNumber?.Length > 100)
            throw new InvalidOperationException("Reference number cannot exceed 100 characters.");
        if (details.Lines == null || details.Lines.Count == 0)
            throw new InvalidOperationException("Add at least one transaction line.");

        // Validate and copy all input lines before replacing the current draft.
        var transactionLines = new List<TransactionLine>();

        foreach (var lineDetails in details.Lines)
        {
            var transactionLine = new TransactionLine(lineDetails);

            transactionLines.Add(transactionLine);
        }

        EntryDate = details.EntryDate.Date;
        CustomerId = details.CustomerId;
        SupplierId = details.SupplierId;
        SalesInvoiceId = details.SalesInvoiceId;
        PurchaseInvoiceId = details.PurchaseInvoiceId;
        CurrencyId = details.CurrencyId;
        Description = details.Description.Trim();
        ReferenceNumber = details.ReferenceNumber?.Trim();
        _lines.Clear();
        _lines.AddRange(transactionLines);
    }
}

namespace TireManagement.BLL.VModels.Suppliers;

public class SupplierStatementDto
{
    public Guid SupplierId { get; set; }

    public string SupplierName { get; set; }
        = string.Empty;

    public Guid CurrencyId { get; set; }

    public string CurrencyCode { get; set; }
        = string.Empty;

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public decimal OpeningBalance { get; set; }

    public decimal TotalDebit { get; set; }

    public decimal TotalCredit { get; set; }

    public decimal ClosingBalance { get; set; }

    public List<SupplierStatementLineDto>
        Transactions
    { get; set; } = new();
}
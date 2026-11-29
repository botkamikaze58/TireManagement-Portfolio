namespace TireManagement.BLL.VModels.Finance;

public class MoneyInvoiceDto
{
    public Guid Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public decimal RemainingAmount { get; set; }
}

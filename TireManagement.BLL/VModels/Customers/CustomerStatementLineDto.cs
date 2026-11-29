using System;

namespace TireManagement.BLL.VModels.Customers;

public class CustomerStatementLineDto
{
    public DateTime Date { get; set; }

    public string TransactionType { get; set; } = string.Empty;

    public string ReferenceNumber { get; set; } = string.Empty;

    public decimal Debit { get; set; }

    public decimal Credit { get; set; }

    public decimal Balance { get; set; }

    public string? Notes { get; set; }
}

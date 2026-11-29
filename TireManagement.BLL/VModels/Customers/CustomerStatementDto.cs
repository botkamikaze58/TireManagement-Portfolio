using System;
using System.Collections.Generic;

namespace TireManagement.BLL.VModels.Customers;

public class CustomerStatementDto
{
    public Guid CustomerId { get; set; }

    public string CustomerNameEn { get; set; } = string.Empty;

    public Guid CurrencyId { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;

    public DateTime? FromDate { get; set; }

    public DateTime? ToDate { get; set; }

    public decimal OpeningBalance { get; set; }

    public decimal TotalDebit { get; set; }

    public decimal TotalCredit { get; set; }

    public decimal ClosingBalance { get; set; }

    public List<CustomerStatementLineDto> Transactions { get; set; } = new();
}

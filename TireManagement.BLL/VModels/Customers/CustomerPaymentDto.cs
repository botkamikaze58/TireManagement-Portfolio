using System;

namespace TireManagement.BLL.VModels.Customers;

public class CustomerPaymentDto
{
    public Guid Id { get; set; }

    public string PaymentNumber { get; set; } = string.Empty;

    public DateTime PaymentDate { get; set; }

    public Guid CustomerId { get; set; }

    public string CustomerNameEn { get; set; } = string.Empty;

    public Guid CurrencyId { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;

    public decimal ExchangeRate { get; set; }

    public decimal Amount { get; set; }

    public decimal BaseCurrencyAmount { get; set; }

    public PaymentMethod PaymentMethod { get; set; }

    public string? ReferenceNumber { get; set; }

    public string? Notes { get; set; }

    public CustomerPaymentStatus Status { get; set; }
}

using System;
using System.ComponentModel.DataAnnotations;

namespace TireManagement.BLL.VModels.Customers;

public class CustomerPaymentCreateDto
{
    [Required]
    public DateTime PaymentDate { get; set; } = DateTime.Today;

    [Required]
    public Guid CustomerId { get; set; }

    [Required]
    public Guid CurrencyId { get; set; }

    [Range(0.000001, 999999)]
    public decimal ExchangeRate { get; set; } = 1;

    [Range(0.01, 999999999)]
    public decimal Amount { get; set; }

    [Required]
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;

    [MaxLength(50)]
    public string? ReferenceNumber { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TireManagement.BLL.VModels.Sales;

public class SalesInvoiceCreateDto
{
    public bool IsProforma { get; set; }

    [Range(0, 100)]
    public decimal TaxPercent { get; set; } = 17;

    [Required]
    public DateTime InvoiceDate { get; set; } = DateTime.Today;

    [Required]
    public Guid CompanyId { get; set; }

    [Required]
    public Guid CustomerId { get; set; }

    [Required]
    public Guid CurrencyId { get; set; }

    [Range(0.000001, 999999)]
    public decimal ExchangeRate { get; set; } = 1;

    [Required]
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Cash;

    [Range(0, 999999999)]
    public decimal InvoiceDiscount { get; set; }

    [Range(0, 999999999)]
    public decimal PaidAmount { get; set; }

    [MaxLength(500)]
    public string? WarrantyTerms { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    public List<SalesInvoiceDetailCreateDto> Details { get; set; } = new();
}

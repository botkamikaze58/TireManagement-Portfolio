using System;
using System.Collections.Generic;

namespace TireManagement.BLL.VModels.Sales;

public class SalesInvoiceDto
{
    public bool IsProforma { get; set; }

    public decimal TaxPercent { get; set; }

    public Guid Id { get; set; }

    public string InvoiceNumber { get; set; } = string.Empty;

    public DateTime InvoiceDate { get; set; }

    public Guid CompanyId { get; set; }

    public string CompanyName { get; set; } = string.Empty;

    public string? CompanyNameAr { get; set; }

    public string? CompanyAddress { get; set; }

    public string? CompanyAddressAr { get; set; }

    public string? CompanyPhone { get; set; }

    public string? CompanySecondPhone { get; set; }

    public string? CompanyFax { get; set; }

    public string? CompanyEmail { get; set; }

    public string? CompanyTaxNumber { get; set; }

    public string? CompanyBusinessActivity { get; set; }

    public string? CustomerAddress { get; set; }

    public string? CustomerEmail { get; set; }

    public Guid WarehouseId { get; set; }

    public string WarehouseName { get; set; } = string.Empty;

    public Guid CustomerId { get; set; }

    public string CustomerNameEn { get; set; } = string.Empty;

    public string? CustomerPhone { get; set; }

    public string? CustomerTaxNumber { get; set; }

    public Guid CurrencyId { get; set; }

    public string CurrencyCode { get; set; } = string.Empty;

    public decimal ExchangeRate { get; set; } = 1;

    public PaymentMethod PaymentMethod { get; set; }

    public decimal SubTotal { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal GrandTotal { get; set; }

    public decimal PaidAmount { get; set; }

    public decimal BalanceAmount { get; set; }

    public SalesInvoiceStatus Status { get; set; }

    public string? WarrantyTerms { get; set; }

    public string? Notes { get; set; }

    public List<SalesInvoiceDetailDto> Details { get; set; } = new();
}

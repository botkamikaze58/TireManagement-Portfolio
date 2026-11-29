using System;

namespace TireManagement.BLL.VModels.Sales;

public class SalesInvoiceDetailDto
{
    public Guid Id { get; set; }

    public Guid ProductId { get; set; }

    public Guid? WarehouseId { get; set; }

    public string WarehouseName { get; set; } = string.Empty;

    public string ProductCode { get; set; } = string.Empty;

    public string? ProductBarcode { get; set; }

    public string ProductNameEn { get; set; } = string.Empty;

    public string ProductNameAr { get; set; } = string.Empty;

    public string? TireSize { get; set; }

    public decimal Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal MinimumSellingPrice { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TaxPercent { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal Total { get; set; }

    public string? Notes { get; set; }
}

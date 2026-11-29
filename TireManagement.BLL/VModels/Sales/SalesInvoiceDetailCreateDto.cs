using System;
using System.ComponentModel.DataAnnotations;

namespace TireManagement.BLL.VModels.Sales;

public class SalesInvoiceDetailCreateDto
{
    [Required]
    public Guid ProductId { get; set; }

    [Required(ErrorMessage = "Select a warehouse for each product.")]
    public Guid? WarehouseId { get; set; }

    [Range(0.001, 999999)]
    public decimal Quantity { get; set; } = 1;

    [Range(0, 999999999)]
    public decimal UnitPrice { get; set; }

    [Range(0, 999999999)]
    public decimal DiscountAmount { get; set; }

    public decimal Total { get; set; }

    [MaxLength(250)]
    public string? Notes { get; set; }
}

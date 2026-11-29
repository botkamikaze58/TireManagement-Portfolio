using System;
using TireManagement.DAL.Entities.Base;
using TireManagement.DAL.Entities.Products;
using TireManagement.DAL.Entities.Inventory;

namespace TireManagement.DAL.Entities.Sales
{
    public class SalesInvoiceDetail : BaseEntity
    {
        public Guid SalesInvoiceId { get; set; }

        public Guid ProductId { get; set; }

        // The warehouse supplying this line; null supports legacy invoices.
        public Guid? WarehouseId { get; set; }
        public virtual Warehouse? Warehouse { get; set; }

        public decimal Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public decimal DiscountAmount { get; set; }

        public decimal TaxPercent { get; set; }

        public decimal TaxAmount { get; set; }

        public decimal Total { get; set; }

        public string? Notes { get; set; }

        public virtual SalesInvoice SalesInvoice { get; set; } = null!;

        public virtual Product Product { get; set; } = null!;
    }
}

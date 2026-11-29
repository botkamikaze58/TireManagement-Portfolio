using TireManagement.DAL.Entities.Base;
using TireManagement.DAL.Entities.Products;

namespace TireManagement.DAL.Entities.Purchasing;

public class PurchaseInvoiceDetail : BaseEntity
{
    public Guid PurchaseInvoiceId { get; set; }

    public Guid ProductId { get; set; }

    public decimal Quantity { get; set; }

    public decimal ReceivedQuantity { get; set; }

    public void Receive(decimal quantity)
    {
        if (quantity <= 0 || quantity > Quantity - ReceivedQuantity)
            throw new InvalidOperationException("Received quantity cannot exceed the remaining invoice quantity.");
        ReceivedQuantity += quantity;
    }

    public decimal UnitCost { get; set; }

    public decimal Total { get; set; }

    public virtual PurchaseInvoice PurchaseInvoice{ get; set; } = null!;

    public virtual Product Product{ get; set; } = null!;
}

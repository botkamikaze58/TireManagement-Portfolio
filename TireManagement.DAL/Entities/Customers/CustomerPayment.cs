using System;
using TireManagement.DAL.Entities.Base;

namespace TireManagement.DAL.Entities.Customers
{
    public class CustomerPayment : BaseAuditableEntity
    {
        public string PaymentNumber { get; set; } = string.Empty;

        public DateTime PaymentDate { get; set; }

        public Guid CustomerId { get; set; }

        public Guid CurrencyId { get; set; }

        public decimal ExchangeRate { get; set; } = 1;

        public decimal Amount { get; set; }

        public decimal BaseCurrencyAmount { get; set; }

        public PaymentMethod PaymentMethod { get; set; }

        public string? ReferenceNumber { get; set; }

        public string? Notes { get; set; }

        public CustomerPaymentStatus Status { get; set; }

        public virtual Customer Customer { get; set; } = null!;

        public virtual Currency Currency { get; set; } = null!;
    }
}

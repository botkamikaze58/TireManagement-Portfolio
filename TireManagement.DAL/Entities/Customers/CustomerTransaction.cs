using System;
using TireManagement.DAL.Entities.Base;

namespace TireManagement.DAL.Entities.Customers
{
    public class CustomerTransaction : BaseAuditableEntity
    {
        public Guid CustomerId { get; set; }

        public Guid? CurrencyId { get; set; }

        public decimal ExchangeRate { get; set; } = 1;

        public DateTime TransactionDate { get; set; }

        public CustomerTransactionType TransactionType { get; set; }

        public decimal Debit { get; set; }

        public decimal Credit { get; set; }

        public decimal Balance { get; set; }

        public string ReferenceType { get; set; } = string.Empty;

        public Guid ReferenceId { get; set; }

        public string? ReferenceNumber { get; set; }

        public string? Notes { get; set; }

        public virtual Customer Customer { get; set; } = null!;

        public virtual Currency? Currency { get; set; }
    }
}

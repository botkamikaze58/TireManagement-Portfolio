using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.Base;
using TireManagement.DAL.Entities.Suppliers;

namespace TireManagement.DAL.Entities
{
    public class Supplier : BaseAuditableEntity
    {
        public Supplier() { } // EF Core


        public void Create(SupplierDetails details)
        {
            Update(details);
        }

        public void Update(SupplierDetails details)
        {
            if (string.IsNullOrWhiteSpace(details.NameEn))
                throw new ArgumentException("Supplier name is required.", nameof(details.NameEn));

            NameEn = details.NameEn.Trim();
            TaxNumber = details.TaxNumber?.Trim();
            CommercialRegistration = details.CommercialRegistration?.Trim();
            ContactPerson = details.ContactPerson?.Trim();
            Phone = details.Phone?.Trim();
            Mobile = details.Mobile?.Trim();
            Email = details.Email?.Trim();
            AddressEn = details.AddressEn?.Trim();
            CurrencyId = details.CurrencyId;
            CreditLimit = details.CreditLimit;
            PaymentTermsDays = details.PaymentTermsDays;
            IsActive = details.IsActive;
        }

        public void Delete() => IsDeleted = true;

        public string NameEn { get; set; } = string.Empty;

        public string? TaxNumber { get; set; }

        public string? CommercialRegistration { get; set; }

        public string? ContactPerson { get; set; }

        public string? Phone { get; set; }

        public string? Mobile { get; set; }

        public string? Email { get; set; }

        public string? AddressEn { get; set; }

        public Guid CurrencyId { get; set; }

        public virtual Currency Currency { get; set; } = null!;

        public decimal CreditLimit { get; set; }

        public int PaymentTermsDays { get; set; }

        public bool IsActive { get; set; } = true;
    }
}

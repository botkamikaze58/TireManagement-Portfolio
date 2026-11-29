using System;
using System.Collections.Generic;
using TireManagement.DAL.Entities.Base;
using TireManagement.DAL.Entities.Customers;
using TireManagement.DAL.Entities.Sales;

namespace TireManagement.DAL.Entities
{
    public class Customer : BaseAuditableEntity
    {
        internal Customer() { } // EF Core

        public void Create(CustomerDetails details)
        {
            Update(details);
        }

        public void Update(CustomerDetails details)
        {
            if (string.IsNullOrWhiteSpace(details.Code))
                throw new ArgumentException("Customer code is required.", nameof(details.Code));
            if (string.IsNullOrWhiteSpace(details.NameEn))
                throw new ArgumentException("Customer name is required.", nameof(details.NameEn));

            Code = details.Code.Trim();
            NameEn = details.NameEn.Trim();
            Phone = details.Phone?.Trim();
            Mobile = details.Mobile?.Trim();
            Email = details.Email?.Trim();
            TaxNumber = details.TaxNumber?.Trim();
            CommercialRegistration = details.CommercialRegistration?.Trim();
            Address = details.Address?.Trim();
            City = details.City?.Trim();
            CustomerType = details.CustomerType;
            CreditLimit = details.CreditLimit;
            PaymentTermsDays = details.PaymentTermsDays;
            IsActive = details.IsActive;
        }

        public void Delete() => IsDeleted = true;

        public string Code { get; set; } = string.Empty;

        public string NameEn { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public string? Mobile { get; set; }

        public string? Email { get; set; }

        public string? TaxNumber { get; set; }

        public string? CommercialRegistration { get; set; }

        public string? Address { get; set; }

        public string? City { get; set; }

        public CustomerType CustomerType { get; set; } = CustomerType.Individual;

        public decimal CreditLimit { get; set; }

        public int PaymentTermsDays { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation Properties
        public virtual ICollection<SalesInvoice> SalesInvoices { get; set; } = new List<SalesInvoice>();

        public virtual ICollection<CustomerTransaction> Transactions { get; set; } = new List<CustomerTransaction>();

        public virtual ICollection<CustomerPayment> Payments { get; set; } = new List<CustomerPayment>();
    }
}

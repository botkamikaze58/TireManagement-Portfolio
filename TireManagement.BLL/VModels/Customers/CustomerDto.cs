using System;

namespace TireManagement.BLL.VModels.Customers;

public class CustomerDto
{
    public Guid Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string NameEn { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public string? Mobile { get; set; }

    public string? Email { get; set; }

    public string? TaxNumber { get; set; }

    public string? CommercialRegistration { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public CustomerType CustomerType { get; set; }

    public decimal CreditLimit { get; set; }

    public int PaymentTermsDays { get; set; }

    public decimal CurrentBalance { get; set; }

    public bool IsActive { get; set; }

}

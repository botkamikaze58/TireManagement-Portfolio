using System;
using System.ComponentModel.DataAnnotations;

namespace TireManagement.BLL.VModels.Customers;

public class UpdateCustomerDto
{
    [Required]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string NameEn { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Phone { get; set; }

    [MaxLength(50)]
    public string? Mobile { get; set; }

    [MaxLength(150)]
    [EmailAddress]
    public string? Email { get; set; }

    [MaxLength(50)]
    public string? TaxNumber { get; set; }

    [MaxLength(50)]
    public string? CommercialRegistration { get; set; }

    [MaxLength(500)]
    public string? Address { get; set; }

    [MaxLength(100)]
    public string? City { get; set; }

    [Required]
    public CustomerType CustomerType { get; set; } = CustomerType.Individual;

    [Range(0, 999999999)]
    public decimal CreditLimit { get; set; }

    [Range(0, 365)]
    public int PaymentTermsDays { get; set; }

    public bool IsActive { get; set; } = true;

}

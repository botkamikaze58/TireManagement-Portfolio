using System.ComponentModel.DataAnnotations;

namespace TireManagement.BLL.VModels.Company;

public class CompanyUpdateDto
{
    [Required]
    public Guid Id { get; set; }

    [Required, MaxLength(200)]
    public string NameEn { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string NameAr { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? TaxNumber { get; set; }

    [MaxLength(50)]
    public string? CommercialRegistration { get; set; }

    [MaxLength(30)]
    public string? SecondPhone { get; set; }

    [MaxLength(30)]
    public string? Fax { get; set; }

    [MaxLength(200)]
    public string? BusinessActivity { get; set; }

    [MaxLength(30)]
    public string? Phone { get; set; }

    [EmailAddress, MaxLength(150)]
    public string? Email { get; set; }

    [MaxLength(500)]
    public string? AddressEn { get; set; }

    [MaxLength(500)]
    public string? AddressAr { get; set; }

    [Required]
    public Guid BaseCurrencyId { get; set; }
}

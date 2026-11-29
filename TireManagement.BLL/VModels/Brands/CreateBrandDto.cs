using System.ComponentModel.DataAnnotations;

namespace TireManagement.BLL.VModels.Brands;

public class CreateBrandDto
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? CountryOfOrigin { get; set; }

    public bool IsActive { get; set; } = true;
}


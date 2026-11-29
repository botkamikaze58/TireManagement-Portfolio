using System.ComponentModel.DataAnnotations;

namespace TireManagement.BLL.VModels.Products;

public class UpdateProductDto
{
    [Required]
    public Guid Id { get; set; }

    [Required, MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(250)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public Guid CategoryId { get; set; }

    public Guid? BrandId { get; set; }

    [Required]
    public Guid UnitId { get; set; }

    public bool IsActive { get; set; }
}

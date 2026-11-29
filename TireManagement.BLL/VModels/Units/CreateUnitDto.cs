using System.ComponentModel.DataAnnotations;

namespace TireManagement.BLL.VModels.Units;

public class CreateUnitDto
{
    [Required]
    [MaxLength(30)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}

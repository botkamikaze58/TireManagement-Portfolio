using System.ComponentModel.DataAnnotations;

namespace TireManagement.BLL.VModels.Units;

public class UpdateUnitDto
{
    [Required]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(30)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}

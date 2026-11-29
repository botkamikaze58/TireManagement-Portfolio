using System.ComponentModel.DataAnnotations;
namespace TireManagement.BLL.VModels.Shippers;
public class CreateShipperDto
{
    [Required, StringLength(200)]
    public string Name { get; set; } = string.Empty;
    [StringLength(200)]
    public string? ContactPerson { get; set; }
    [StringLength(50)]
    public string? Phone { get; set; }
    [EmailAddress, StringLength(200)]
    public string? Email { get; set; }
    [StringLength(500)]
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
}

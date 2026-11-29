using TireManagement.DAL.Entities.Base;
namespace TireManagement.DAL.Entities.Shipping;
public class Shipper : BaseAuditableEntity
{
    public string Name { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;

    public void Create(ShipperDetails details) => Update(details);

    public void Update(ShipperDetails details)
    {
        if (string.IsNullOrWhiteSpace(details.Name))
            throw new InvalidOperationException("Shipper name is required.");
        Name = details.Name.Trim();
        ContactPerson = details.ContactPerson?.Trim();
        Phone = details.Phone?.Trim();
        Email = details.Email?.Trim();
        Address = details.Address?.Trim();
        IsActive = details.IsActive;
    }

    public void Delete()
    {
        IsDeleted = true;
        IsActive = false;
    }
}

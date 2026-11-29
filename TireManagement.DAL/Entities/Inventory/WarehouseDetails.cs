namespace TireManagement.DAL.Entities.Inventory;

public sealed class WarehouseDetails
{
    public Guid? ParentWarehouseId { get; init; }

    public string Code { get; init; } = string.Empty;

    public string NameAr { get; init; } = string.Empty;

    public string NameEn { get; init; } = string.Empty;

    public string? Location { get; init; }

    public string? Phone { get; init; }

    public bool IsActive { get; init; }
}

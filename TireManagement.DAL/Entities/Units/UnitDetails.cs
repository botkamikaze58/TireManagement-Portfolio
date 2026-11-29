namespace TireManagement.DAL.Entities.Units;

public sealed class UnitDetails
{
    public string Code { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public bool IsActive { get; init; }
}

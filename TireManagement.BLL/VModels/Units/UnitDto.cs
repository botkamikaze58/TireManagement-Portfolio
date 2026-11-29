namespace TireManagement.BLL.VModels.Units;

public class UnitDto
{
    public Guid Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string NameAr { get; set; } = string.Empty;

    public string NameEn { get; set; } = string.Empty;

    public string? Symbol { get; set; }

    public decimal ConversionFactor { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedDate { get; set; }

    public string Name => NameEn;
}

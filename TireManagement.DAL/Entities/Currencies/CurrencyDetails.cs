namespace TireManagement.DAL.Entities.Currencies;

public sealed record CurrencyDetails
{
    public string Code { get; init; } = string.Empty;

    public string NameEn { get; init; } = string.Empty;

    public string? Symbol { get; init; }

    public int DecimalPlaces { get; init; } = 2;

    public bool IsActive { get; init; } = true;
}

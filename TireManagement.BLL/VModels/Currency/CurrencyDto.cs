namespace TireManagement.BLL.VModels.Currency;

public class CurrencyDto
{
    public Guid Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public string NameEn { get; set; } = string.Empty;

    public string Symbol { get; set; } = string.Empty;

    public int DecimalPlaces { get; set; }

    public bool IsActive { get; set; }
}

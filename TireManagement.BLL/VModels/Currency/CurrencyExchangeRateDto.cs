namespace TireManagement.BLL.VModels.Currency;

public class CurrencyExchangeRateDto
{
    public Guid Id { get; set; }

    public Guid CurrencyId { get; set; }

    public string CurrencyCode { get; set; }
        = string.Empty;

    public string CurrencyNameEn { get; set; }
        = string.Empty;

    public DateTime RateDate { get; set; }

    public decimal Rate { get; set; }
}

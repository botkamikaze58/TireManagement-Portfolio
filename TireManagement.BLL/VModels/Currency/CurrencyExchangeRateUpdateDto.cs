using System.ComponentModel.DataAnnotations;

namespace TireManagement.BLL.VModels.Currency;

public class CurrencyExchangeRateUpdateDto
{
    [Required]
    public Guid Id { get; set; }

    [Required]
    public Guid CurrencyId { get; set; }

    [Required]
    public DateTime RateDate { get; set; }

    [Range(typeof(decimal), "0.00000001", "79228162514264337593543950335")]
    public decimal Rate { get; set; }
}

using System.ComponentModel.DataAnnotations;

namespace TireManagement.BLL.VModels.Currency;

public class CurrencyUpdateDto
{
    [Required]
    public Guid Id { get; set; }

    [Required, MaxLength(10)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string NameEn { get; set; } = string.Empty;

    [MaxLength(10)]
    public string Symbol { get; set; } = string.Empty;

    [Range(0, 6)]
    public int DecimalPlaces { get; set; } = 2;

    public bool IsActive { get; set; }
}

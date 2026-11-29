namespace TireManagement.BLL.VModels.Products;

public class ProductDto
{
    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string NameAr { get; set; } = string.Empty;
    public string NameEn { get; set; } = string.Empty;
    public ProductType ProductType { get; set; } = ProductType.General;
    public Guid CategoryId { get; set; }
    public string CategoryNameAr { get; set; } = string.Empty;
    public string CategoryNameEn { get; set; } = string.Empty;
    public Guid? BrandId { get; set; }
    public string? BrandNameAr { get; set; }
    public string? BrandNameEn { get; set; }
    public Guid UnitId { get; set; }
    public string UnitNameAr { get; set; } = string.Empty;
    public string UnitNameEn { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public string Name => NameEn;
}

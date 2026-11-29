using TireManagement.DAL.Entities;

namespace TireManagement.Tests;

public class BrandTests
{
    [Fact]
    public void CreateAndUpdateMaintainBrandValues()
    {
        var brand = Brand.Create("CODE", "  Michelin  ", true, "France");
        Assert.Equal("Michelin", brand.NameEn);
        Assert.Equal("Michelin", brand.NameAr);
        Assert.Equal("France", brand.CountryOfOrigin);

        brand.Update(" Pirelli ", false, "Italy");
        Assert.Equal("Pirelli", brand.NameEn);
        Assert.Equal("Pirelli", brand.NameAr);
        Assert.Equal("Italy", brand.CountryOfOrigin);
        Assert.False(brand.IsActive);
    }

    [Fact]
    public void InvalidUpdateDoesNotChangeBrand()
    {
        var brand = Brand.Create("CODE", "Brand", true);
        Assert.Throws<ArgumentException>(() => brand.Update(" ", false, null));
        Assert.Equal("Brand", brand.NameEn);
        Assert.True(brand.IsActive);
    }

    [Fact]
    public void DeleteMarksBrandAsDeleted()
    {
        var brand = Brand.Create("CODE", "Brand", true);
        brand.Delete();
        Assert.True(brand.IsDeleted);
    }
}

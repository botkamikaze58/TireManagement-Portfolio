using TireManagement.DAL.Entities.Base;
using TireManagement.DAL.Entities.Products;

namespace TireManagement.DAL.Entities;

public class Brand : BaseLookupEntity
{
    private Brand() { } // EF Core

    private Brand(string code, string name, bool isActive, string? countryOfOrigin)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Brand code is required.", nameof(code));

        Code = code;
        Update(name, isActive, countryOfOrigin);
    }

    public static Brand Create(string code, string name, bool isActive, string? countryOfOrigin = null)
    {
        return new(code, name, isActive, countryOfOrigin);
    }

    public string? CountryOfOrigin { get; private set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public void Update(string name, bool isActive, string? countryOfOrigin)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Brand name is required.", nameof(name));

        NameAr = name.Trim();
        NameEn = name.Trim();
        IsActive = isActive;
        CountryOfOrigin = countryOfOrigin;
    }

    public void Delete()
    {
        IsDeleted = true;
    }
}

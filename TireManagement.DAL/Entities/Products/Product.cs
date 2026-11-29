using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.Base;
using TireManagement.DAL.Entities.Inventory;

namespace TireManagement.DAL.Entities.Products
{
    public class Product : BaseLookupEntity
    {
        private Product() { } // EF Core

        private Product(string code, string name, Guid categoryId, Guid? brandId, Guid unitId, bool isActive)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Product code is required.", nameof(code));

            Code = code;
            ProductType = ProductType.General;
            Update(code, name, categoryId, brandId, unitId, isActive);
        }

        public static Product Create(string code, string name, Guid categoryId, Guid? brandId, Guid unitId, bool isActive)
            => new(code, name, categoryId, brandId, unitId, isActive);

        public void Update(string code, string name, Guid categoryId, Guid? brandId, Guid unitId, bool isActive)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Product code is required.", nameof(code));
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name is required.", nameof(name));
            if (categoryId == Guid.Empty || unitId == Guid.Empty)
                throw new ArgumentException("Category and unit are required.");

            Code = code.Trim();
            NameAr = name.Trim();
            NameEn = name.Trim();
            CategoryId = categoryId;
            BrandId = brandId;
            UnitId = unitId;
            IsActive = isActive;
        }

        public void Delete() => IsDeleted = true;

        // Product Type
        public ProductType ProductType { get; set; } = ProductType.Tire;

        // Category relationship: the foreign key is stored on Product.
        public Guid CategoryId { get; set; }
        public virtual Category Category { get; set; } = null!;

        // Brand relationship.
        public Guid? BrandId { get; set; }
        public virtual Brand? Brand { get; set; }

        // Unit relationship.
        public Guid UnitId { get; set; }
        public virtual Unit Unit { get; set; } = null!;

        // Stock records for this product.
        public virtual ICollection<WarehouseStock> WarehouseStocks { get; set; } = new List<WarehouseStock>();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.Base;
using TireManagement.DAL.Entities.Products;

namespace TireManagement.DAL.Entities
{
    public class Category : BaseLookupEntity
    {
        // Category-specific details. Code, names, status and audit fields are inherited.
        public string? Description { get; private set; }

        // Products in this category; the foreign key is Product.CategoryId.
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();

        // Constructors and operations maintain the category's state.
        private Category() { } // EF Core

        private Category(string code, string nameAr, string nameEn, string? description, bool isActive)
        {
            Update(code, nameAr, nameEn, description, isActive);
        }

        public static Category Create(string code, string nameAr, string nameEn, string? description, bool isActive)
            => new(code, nameAr, nameEn, description, isActive);

        public void Update(string code, string nameAr, string nameEn, string? description, bool isActive)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Category code is required.", nameof(code));
            if (string.IsNullOrWhiteSpace(nameAr))
                throw new ArgumentException("Arabic category name is required.", nameof(nameAr));
            if (string.IsNullOrWhiteSpace(nameEn))
                throw new ArgumentException("English category name is required.", nameof(nameEn));

            Code = code;
            NameAr = nameAr;
            NameEn = nameEn;
            Description = description;
            IsActive = isActive;
        }

        public void Delete() => IsDeleted = true;

    }
}

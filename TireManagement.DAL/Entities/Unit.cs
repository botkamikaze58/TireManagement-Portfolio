using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.Base;
using TireManagement.DAL.Entities.Products;
using TireManagement.DAL.Entities.Units;

namespace TireManagement.DAL.Entities
{
    public class Unit : BaseLookupEntity
    {
        public void Create(UnitDetails details)
        {
            Update(details);
            IsDeleted = false;
        }

        public void Update(UnitDetails details)
        {
            if (string.IsNullOrWhiteSpace(details.Code))
                throw new ArgumentException("Unit code is required.", nameof(details.Code));

            if (string.IsNullOrWhiteSpace(details.Name))
                throw new ArgumentException("Unit name is required.", nameof(details.Name));

            Code = details.Code.Trim();
            NameAr = details.Name.Trim();
            NameEn = details.Name.Trim();
            Symbol = details.Code.Trim();
            ConversionFactor = 1;
            IsActive = details.IsActive;
        }

        public void Delete()
        {
            IsDeleted = true;
        }

        public string? Symbol { get; set; }

        public decimal ConversionFactor { get; set; } = 1;

        public virtual ICollection<Product> Products { get; set; }
            = new List<Product>();
    }
}

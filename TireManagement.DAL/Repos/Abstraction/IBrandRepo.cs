using TireManagement.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.Products;

namespace TireManagement.DAL.Repos.Abstraction
{
    public interface IBrandRepo : IGenericRepository<Brand>
    {
        
        Task<Brand> CreateBrandAsync(string code, string name, bool isActive, string? countryOfOrigin);
        void UpdateBrand(Brand brand, string name, bool isActive, string? countryOfOrigin);
        void DeleteBrand(Brand brand);

        Task<IEnumerable<Brand>> GetActiveAsync();
        Task<bool> CodeExistsAsync(string code, Guid? excludeId = null);
    }
}


using TireManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Products;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.DAL.Repos.Implementation
{
    public class BrandRepo : GenericRepository<Brand>, IBrandRepo
    {
        public BrandRepo(ApplicationDbContext context) : base(context) 
        { 
        }

        public async Task<Brand> CreateBrandAsync(string code, string name, bool isActive, string? countryOfOrigin)
        {
            var brand = Brand.Create(code, name, isActive, countryOfOrigin);
            await AddAsync(brand);
            return brand;
        }

        public void UpdateBrand(Brand brand, string name, bool isActive, string? countryOfOrigin)
        {
            brand.Update(name, isActive, countryOfOrigin);
        }

        public void DeleteBrand(Brand brand)
        {
            brand.Delete();
            _dbSet.Remove(brand); // DbContext converts removal to an audited soft delete.
        }
        public async Task<IEnumerable<Brand>> GetActiveAsync()
        {
            return await _dbSet.Where(b => b.IsActive && !b.IsDeleted).ToListAsync();
        }

        public async Task<bool> CodeExistsAsync(string code, Guid? excludeId = null)
        {
            return await _dbSet.AnyAsync(b => b.Code == code && (!excludeId.HasValue || b.Id != excludeId.Value) && !b.IsDeleted);
        }
    }
}


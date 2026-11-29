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
    public class ProductRepo : GenericRepository<Product>, IProductRepo
    {
        public ProductRepo(ApplicationDbContext context) : base(context) { }

        public async Task<Product> CreateProductAsync(string code, string name, Guid categoryId, Guid? brandId, Guid unitId, bool isActive)
        {
            var product = Product.Create(code, name, categoryId, brandId, unitId, isActive);
            await AddAsync(product);
            return product;
        }

        public void UpdateProduct(Product product, string code, string name, Guid categoryId, Guid? brandId, Guid unitId, bool isActive)
            => product.Update(code, name, categoryId, brandId, unitId, isActive);

        public void SoftDeleteProduct(Product product)
        {
            product.Delete();
            base.Delete(product);
        }

        private IQueryable<Product> WithDetails()
        {
            var x = _dbSet.Include(p => p.Category)
                .Include(p => p.Brand).Include(p => p.Unit);

            return x;
        }

        public Task<List<Product>> GetAllWithLookupsAsync(ProductType? productType = null)
        {
            var query = WithDetails();
            if (productType.HasValue)
                query = query.Where(p => p.ProductType == productType.Value);
            return query.OrderBy(p => p.NameEn).ToListAsync();
        }

        public Task<Product?> GetByCodeWithLookupsAsync(string code)
            => WithDetails().FirstOrDefaultAsync(p => p.Code == code);

        public async Task<bool> CodeExistsAsync(string code, Guid? excludeId = null)
        {
            return await _dbSet.AnyAsync(p => p.Code == code && (!excludeId.HasValue || p.Id != excludeId.Value) && !p.IsDeleted);
        }

        public async Task<IEnumerable<Product>> GetActiveProductsAsync()
        {
            return await _dbSet.Where(p => p.IsActive && !p.IsDeleted).ToListAsync();
        }

        public async Task<Product?> GetByIdWithLookupsAsync(Guid id)
        {
            return await WithDetails()
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);
        }
    }
}

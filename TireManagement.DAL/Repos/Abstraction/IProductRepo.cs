using TireManagement.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.Products;

namespace TireManagement.DAL.Repos.Abstraction
{
    public interface IProductRepo : IGenericRepository<Product>
    {
        Task<Product> CreateProductAsync(string code, string name, Guid categoryId, Guid? brandId, Guid unitId, bool isActive);
        void UpdateProduct(Product product, string code, string name, Guid categoryId, Guid? brandId, Guid unitId, bool isActive);
        void SoftDeleteProduct(Product product);
        Task<List<Product>> GetAllWithLookupsAsync(ProductType? productType = null);
        Task<Product?> GetByCodeWithLookupsAsync(string code);
        Task<bool> CodeExistsAsync(string code, Guid? excludeId = null);
        Task<IEnumerable<Product>> GetActiveProductsAsync();
        Task<Product?> GetByIdWithLookupsAsync(Guid id);
    }
}

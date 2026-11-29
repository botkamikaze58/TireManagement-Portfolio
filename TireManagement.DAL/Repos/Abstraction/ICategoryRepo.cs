using TireManagement.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.Products;

namespace TireManagement.DAL.Repos.Abstraction
{
    public interface ICategoryRepo : IGenericRepository<Category>
    {
        Task<Category> CreateCategoryAsync(string code, string nameAr, string nameEn, string? description, bool isActive);
        void UpdateCategory(Category category, string code, string nameAr, string nameEn, string? description, bool isActive);
        void DeleteCategory(Category category);
        Task<IEnumerable<Category>> GetActiveAsync();
        Task<bool> CodeExistsAsync(string code, Guid? excludeId = null);
    }
}

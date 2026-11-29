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
    public class CategoryRepo : GenericRepository<Category>, ICategoryRepo
    {
        public CategoryRepo(ApplicationDbContext context) : base(context) { }

        public async Task<Category> CreateCategoryAsync(string code, string nameAr, string nameEn, string? description, bool isActive)
        {
            var category = Category.Create(code, nameAr, nameEn, description, isActive);
            await AddAsync(category);

            return category;
        }
        
        

        public void UpdateCategory(Category category, string code, string nameAr, string nameEn, string? description, bool isActive)
        {
            category.Update(code, nameAr, nameEn, description, isActive);
        }

        public void DeleteCategory(Category category)
        {
            category.Delete();
            base.Delete(category); // DbContext applies soft-delete audit fields.
        }

        public async Task<IEnumerable<Category>> GetActiveAsync()
        {
            return await _dbSet.Where(c => c.IsActive && !c.IsDeleted).ToListAsync();
        }

        public async Task<bool> CodeExistsAsync(string code, Guid? excludeId = null)
        {
            return await _dbSet.AnyAsync(c => c.Code == code && (!excludeId.HasValue || c.Id != excludeId.Value) && !c.IsDeleted);
        }
    }
}

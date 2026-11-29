using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TireManagement.BLL.VModels.Categories;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unit;
        private readonly IMapper _mapper;

        public CategoryService(
            IUnitOfWork unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            var categories = await _unit.Categories.GetAllAsync();
            return _mapper.Map<List<CategoryDto>>(categories);
        }

        public async Task<CategoryDto?> GetByIdAsync(Guid id)
        {
            var category = await _unit.Categories.GetByIdAsync(id);
            return category is null || category.IsDeleted ? null : _mapper.Map<CategoryDto>(category);
        }

        public async Task<Guid> CreateAsync(
            CreateCategoryDto dto)
        {
            var codeExists =
                await _unit.Categories.ExistsAsync(
                    x => x.Code == dto.Code);

            if (codeExists)
            {
                throw new InvalidOperationException(
                    "Category code already exists.");
            }

            var entity = await _unit.Categories.CreateCategoryAsync(
                dto.Code, dto.NameAr, dto.NameEn, dto.Description, dto.IsActive);

            await _unit.SaveAsync();

            return entity.Id;
        }

        public async Task UpdateAsync(
            UpdateCategoryDto dto)
        {
            var entity =
                await _unit.Categories.GetByIdAsync(dto.Id);

            if (entity == null)
            {
                throw new InvalidOperationException(
                    "Category not found.");
            }

            var codeExists =
                await _unit.Categories.ExistsAsync(
                    x =>
                        x.Id != dto.Id &&
                        x.Code == dto.Code);

            if (codeExists)
            {
                throw new InvalidOperationException(
                    "Category code already exists.");
            }

            _unit.Categories.UpdateCategory(
                entity, dto.Code, dto.NameAr, dto.NameEn, dto.Description, dto.IsActive);

            await _unit.SaveAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity =
                await _unit.Categories.GetByIdAsync(id);

            if (entity == null)
                return;

            _unit.Categories.DeleteCategory(entity);

            await _unit.SaveAsync();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TireManagement.BLL.VModels.Products;

namespace TireManagement.BLL.Services.Abstraction;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllAsync();

    Task<IEnumerable<ProductDto>> GetByTypeAsync(ProductType productType);

    Task<ProductDto?> GetByIdAsync(Guid id);

    Task<ProductDto?> GetByCodeAsync(string code);


    Task<Guid> CreateAsync(CreateProductDto dto);

    Task UpdateAsync(UpdateProductDto dto);

    Task DeleteAsync(Guid id);
}

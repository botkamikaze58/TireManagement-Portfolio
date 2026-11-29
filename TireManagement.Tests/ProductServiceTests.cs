using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TireManagement.BLL.Common;
using TireManagement.BLL.Services.Implementation;
using TireManagement.BLL.VModels.Products;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Interfaces;
using TireManagement.DAL.Repos.Implementation;

namespace TireManagement.Tests;

public class ProductServiceTests
{
    private sealed class CurrentUser : ICurrentUserService
    {
        public string? UserId => "test-user";
    }

    [Fact]
    public async Task ProductCrudPersistsDetailsAndAuditedSoftDelete()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var context = new ApplicationDbContext(options, new CurrentUser());
        var category = Category.Create("CAT", "Category AR", "Category EN", null, true);
        var brand = Brand.Create("BRAND", "Brand", true);
        var unit = new Unit { Code = "UNIT", NameAr = "Unit AR", NameEn = "Unit EN", IsActive = true };
        context.AddRange(category, brand, unit);
        await context.SaveChangesAsync();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddBLLServices();
        using var provider = services.BuildServiceProvider();
        var mapper = provider.GetRequiredService<AutoMapper.IMapper>();
        var service = new ProductService(new UnitOfWork(context), mapper);
        var id = await service.CreateAsync(new CreateProductDto
        {
            Code = "TIRE-001", Name = "Tire", CategoryId = category.Id, BrandId = brand.Id, UnitId = unit.Id, IsActive = true
        });
        context.ChangeTracker.Clear();
        var product = await service.GetByIdAsync(id);
        Assert.NotNull(product);
        Assert.Equal("Tire", product.Name);
        Assert.Equal(category.Id, product.CategoryId);
        Assert.Equal(brand.Id, product.BrandId);
        Assert.Equal(unit.Id, product.UnitId);
        Assert.Equal("Category EN", product.CategoryNameEn);
        Assert.Equal("Brand", product.BrandNameEn);
        Assert.Equal("Unit EN", product.UnitNameEn);
        Assert.Equal(id, (await service.GetByCodeAsync(product.Code))!.Id);
        Assert.Contains(await service.GetByTypeAsync(product.ProductType), p => p.Id == id);
        Assert.Contains(await service.GetAllAsync(), p => p.Id == id);
        var secondId = await service.CreateAsync(new CreateProductDto
        {
            Code = "TIRE-001", Name = "Another tire", CategoryId = category.Id,
            BrandId = brand.Id, UnitId = unit.Id, IsActive = true
        });
        Assert.NotEqual(id, secondId);
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(new CreateProductDto
        {
            Code = "DIFFERENT", Name = " tire ", CategoryId = category.Id,
            BrandId = brand.Id, UnitId = unit.Id, IsActive = true
        }));
        await service.UpdateAsync(new UpdateProductDto
        {
            Id = secondId, Code = "TIRE-001", Name = "Another tire", CategoryId = category.Id,
            BrandId = brand.Id, UnitId = unit.Id, IsActive = true
        });
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.UpdateAsync(new UpdateProductDto
        {
            Id = secondId, Code = "TIRE-001", Name = "TIRE", CategoryId = category.Id,
            BrandId = brand.Id, UnitId = unit.Id, IsActive = true
        }));
        await service.UpdateAsync(new UpdateProductDto
        {
            Id = id, Code = "TIRE-002", Name = "Updated", CategoryId = category.Id, BrandId = brand.Id, UnitId = unit.Id, IsActive = false
        });
        context.ChangeTracker.Clear();
        product = await service.GetByIdAsync(id);
        Assert.Equal("Updated", product!.Name);
        Assert.Equal("TIRE-002", product.Code);
        Assert.False(product.IsActive);
        await service.DeleteAsync(id);
        context.ChangeTracker.Clear();
        Assert.Null(await service.GetByIdAsync(id));
        var deleted = await context.Products.IgnoreQueryFilters().SingleAsync(x => x.Id == id);
        Assert.True(deleted.IsDeleted);
        Assert.Equal("test-user", deleted.DeletedBy);
        Assert.NotNull(deleted.DeletedDate);
    }
}

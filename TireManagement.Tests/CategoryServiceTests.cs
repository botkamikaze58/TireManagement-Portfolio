using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TireManagement.BLL.Common;
using TireManagement.BLL.Services.Implementation;
using TireManagement.BLL.VModels.Categories;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Interfaces;
using TireManagement.DAL.Repos.Implementation;

namespace TireManagement.Tests;

public class CategoryServiceTests
{
    private sealed class CurrentUser : ICurrentUserService
    {
        public string? UserId => "test-user";
    }

    [Fact]
    public async Task CategoryCrudUsesEntityBehaviorAndPreservesDeletionAudit()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var context = new ApplicationDbContext(options, new CurrentUser());
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddBLLServices();
        using var provider = services.BuildServiceProvider();
        var mapper = provider.GetRequiredService<AutoMapper.IMapper>();
        var source = new CategoryDto { Id = Guid.NewGuid(), Code = "CAT", NameAr = "Arabic", NameEn = "English", Description = "Details", IsActive = true };
        var edit = mapper.Map<UpdateCategoryDto>(source);
        Assert.Equal(source.Id, edit.Id);
        Assert.Equal(source.Code, edit.Code);
        Assert.Equal(source.NameAr, edit.NameAr);
        Assert.Equal(source.NameEn, edit.NameEn);
        Assert.Equal(source.Description, edit.Description);
        Assert.True(edit.IsActive);
        var service = new CategoryService(new UnitOfWork(context), mapper);
        var id = await service.CreateAsync(new CreateCategoryDto
        {
            Code = "CAT1", NameAr = "Arabic", NameEn = "English", Description = "Original", IsActive = true
        });
        context.ChangeTracker.Clear();
        var created = await service.GetByIdAsync(id);
        Assert.NotNull(created);
        Assert.Equal("CAT1", created.Code);
        Assert.Equal("Arabic", created.NameAr);
        Assert.Equal("English", created.NameEn);
        Assert.Equal("Original", created.Description);
        Assert.True(created.IsActive);
        Assert.NotEqual(default, created.CreatedDate);
        Assert.Null(created.ModifiedDate);
        Assert.Equal(id, Assert.Single(await service.GetAllAsync()).Id);
        Assert.Null(await service.GetByIdAsync(Guid.NewGuid()));
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(new CreateCategoryDto
        {
            Code = "CAT1", NameAr = "Other", NameEn = "Other"
        }));
        await service.UpdateAsync(new UpdateCategoryDto
        {
            Id = id, Code = "CAT2", NameAr = "New Arabic", NameEn = "New English", Description = "Updated", IsActive = false
        });
        context.ChangeTracker.Clear();
        var updated = await service.GetByIdAsync(id);
        Assert.NotNull(updated);
        Assert.Equal("CAT2", updated.Code);
        Assert.Equal("New Arabic", updated.NameAr);
        Assert.Equal("New English", updated.NameEn);
        Assert.Equal("Updated", updated.Description);
        Assert.False(updated.IsActive);
        Assert.Equal(created.CreatedDate, updated.CreatedDate);
        Assert.NotNull(updated.ModifiedDate);
        Assert.True(updated.ModifiedDate >= created.CreatedDate);
        await service.DeleteAsync(id);
        Assert.Null(await service.GetByIdAsync(id));
        Assert.Empty(await service.GetAllAsync());
        context.ChangeTracker.Clear();
        Assert.Null(await service.GetByIdAsync(id));
        var deleted = await context.Categories.IgnoreQueryFilters().SingleAsync(x => x.Id == id);
        Assert.True(deleted.IsDeleted);
        Assert.Equal("test-user", deleted.DeletedBy);
        Assert.NotNull(deleted.DeletedDate);
    }

    [Fact]
    public void InvalidUpdateLeavesCategoryUnchanged()
    {
        var category = Category.Create("CAT", "Arabic", "English", null, true);
        Assert.Throws<ArgumentException>(() => category.Update("NEW", "Arabic", " ", null, false));
        Assert.Equal("CAT", category.Code);
        Assert.True(category.IsActive);
    }
}

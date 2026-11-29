using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TireManagement.BLL.Common;
using TireManagement.BLL.Services.Implementation;
using TireManagement.BLL.VModels.Brands;
using TireManagement.DAL.Database;
using TireManagement.DAL.Interfaces;
using TireManagement.DAL.Repos.Implementation;

namespace TireManagement.Tests;

public class BrandServiceTests
{
    private sealed class CurrentUser : ICurrentUserService
    {
        public string? UserId => "test-user";
    }

    [Fact]
    public async Task CountryOfOriginIsSavedUpdatedAndReturned()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var context = new ApplicationDbContext(options, new CurrentUser());
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddBLLServices();
        using var provider = services.BuildServiceProvider();
        var mapper = provider.GetRequiredService<AutoMapper.IMapper>();
        var source = new BrandDto { Id = Guid.NewGuid(), NameEn = "Michelin", CountryOfOrigin = "France", IsActive = true };
        var edit = mapper.Map<UpdateBrandDto>(source);
        Assert.Equal(source.Id, edit.Id);
        Assert.Equal(source.NameEn, edit.Name);
        Assert.Equal(source.CountryOfOrigin, edit.CountryOfOrigin);
        Assert.True(edit.IsActive);
        var service = new BrandService(new UnitOfWork(context), mapper);

        var id = await service.CreateAsync(new CreateBrandDto
        {
            Name = "Michelin", CountryOfOrigin = "France", IsActive = true
        });
        Assert.Equal("France", (await service.GetByIdAsync(id))!.CountryOfOrigin);
        var created = await service.GetByIdAsync(id);
        Assert.NotEqual(default, created!.CreatedDate);
        Assert.Null(created.ModifiedDate);
        Assert.Equal("France", Assert.Single(await service.GetAllAsync()).CountryOfOrigin);
        Assert.Null(await service.GetByIdAsync(Guid.NewGuid()));

        await service.UpdateAsync(new UpdateBrandDto
        {
            Id = id, Name = "Michelin", CountryOfOrigin = "Italy", IsActive = true
        });
        Assert.Equal("Italy", (await service.GetByIdAsync(id))!.CountryOfOrigin);
        var updated = await service.GetByIdAsync(id);
        Assert.Equal(created.CreatedDate, updated!.CreatedDate);
        Assert.NotNull(updated.ModifiedDate);
        Assert.True(updated.ModifiedDate >= created.CreatedDate);

        await service.DeleteAsync(id);
        Assert.Null(await service.GetByIdAsync(id));
        Assert.Empty(await service.GetAllAsync());
        var deleted = await context.Brands.IgnoreQueryFilters().SingleAsync(x => x.Id == id);
        Assert.True(deleted.IsDeleted);
        Assert.Equal("test-user", deleted.DeletedBy);
        Assert.NotNull(deleted.DeletedDate);
    }
}

using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TireManagement.BLL.Common;
using TireManagement.BLL.Services.Implementation;
using TireManagement.BLL.VModels.Finance;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Finance;
using TireManagement.DAL.Entities.Inventory;
using TireManagement.DAL.Repos.Implementation;

namespace TireManagement.Tests;

public class CashBankAccountServiceTests
{
    [Fact]
    public async Task CompanyIsAutomaticAndCrudPreservesMappingsAndUniqueness()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var context = new ApplicationDbContext(options, null!);
        var unit = new UnitOfWork(context);
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddBLLServices();
        using var provider = services.BuildServiceProvider();
        var mapper = provider.GetRequiredService<IMapper>();
        var service = new CashBankAccountService(unit, mapper);
        var currency = new Currency { Code = "AED", NameEn = "Dirham", IsActive = true };
        var company = new Company { NameEn = "Our company", BaseCurrencyId = currency.Id };
        var warehouse = unit.Warehouses.CreateWarehouse(new WarehouseDetails
        {
            Code = "MAIN", NameEn = "Main warehouse", NameAr = "Main", IsActive = true
        });
        context.AddRange(currency, warehouse);
        await context.SaveChangesAsync();

        var create = new CreateCashBankAccountDto
        {
            Code = " MAIN ", Name = " Treasury ", CurrencyId = currency.Id,
            WarehouseId = warehouse.Id, AccountType = CashBankAccountType.WarehouseTreasury
        };
        var missingCompany = await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(create));
        Assert.Contains("Set up your company", missingCompany.Message);
        context.Add(company);
        await context.SaveChangesAsync();
        var id = await service.CreateAsync(create);
        Assert.Equal(company.Id, (await unit.CashBankAccounts.GetByIdAsync(id))!.CompanyId);
        var dto = (await service.GetByIdAsync(id))!;
        Assert.Equal("MAIN", dto.Code);
        Assert.Equal("Treasury", dto.Name);
        Assert.Equal("AED", dto.CurrencyCode);
        Assert.Equal("Main warehouse", dto.WarehouseName);

        var edit = mapper.Map<UpdateCashBankAccountDto>(dto);
        edit.Name = "Renamed treasury";
        await service.UpdateAsync(edit);
        Assert.Equal("Renamed treasury", (await service.GetByIdAsync(id))!.Name);
        create.Code = "main";
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(create));
        create.Code = "OTHER";
        var duplicateTreasury = await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(create));
        Assert.Contains("already has a treasury", duplicateTreasury.Message);

        var bank = new CreateCashBankAccountDto
        {
            Code = "BANK", Name = "Company bank", AccountType = CashBankAccountType.BankAccount,
            CurrencyId = currency.Id, BankName = " Our bank ", BankAccountNumber = " 123 "
        };
        var bankId = await service.CreateAsync(bank);
        var bankDto = (await service.GetByIdAsync(bankId))!;
        Assert.Null(bankDto.WarehouseId);
        Assert.Null(bankDto.WarehouseName);
        Assert.Equal("Our bank", bankDto.BankName);
        Assert.Equal("123", bankDto.BankAccountNumber);
        Assert.Equal(2, (await service.GetAllAsync()).Count);

        bank.Code = "INVALID";
        bank.WarehouseId = warehouse.Id;
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(bank));
        bank.WarehouseId = null;
        currency.IsActive = false;
        await context.SaveChangesAsync();
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(bank));
        currency.IsActive = true;
        await context.SaveChangesAsync();

        var extraCompany = new Company { NameEn = "Extra company", BaseCurrencyId = currency.Id };
        context.Add(extraCompany);
        await context.SaveChangesAsync();
        var ambiguousCompany = await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(bank));
        Assert.Contains("requires one company", ambiguousCompany.Message);
        extraCompany.IsDeleted = true;
        await context.SaveChangesAsync();

        await service.DeleteAsync(id);
        Assert.Null(await service.GetByIdAsync(id));
        Assert.Single(await service.GetAllAsync());
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.UpdateAsync(edit));
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.DeleteAsync(id));
    }
}

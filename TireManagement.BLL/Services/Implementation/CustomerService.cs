using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using TireManagement.BLL.VModels.Customers;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Customers;
using TireManagement.BLL.Services.Abstraction;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

public class CustomerService : ICustomerService
{
    private readonly IUnitOfWork _unit;
    private readonly IMapper _mapper;

    public CustomerService(IUnitOfWork unit, IMapper mapper)
    {
        _unit = unit;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CustomerDto>> GetAllAsync()
    {
        var customerQuery = _unit.Customers
            .GetQueryable()
            .Where(x => !x.IsDeleted)
            .OrderBy(x => x.Code);

        return await customerQuery
            .ProjectTo<CustomerDto>(_mapper.ConfigurationProvider)
            .ToListAsync();
    }

    public async Task<CustomerDto?> GetByIdAsync(Guid id)
    {
        var customerQuery = _unit.Customers
            .GetQueryable()
            .Where(x => x.Id == id && !x.IsDeleted);

        return await customerQuery
            .ProjectTo<CustomerDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<CustomerDto?> GetByCodeAsync(string code)
    {
        code = code.Trim();

        var customerQuery = _unit.Customers
            .GetQueryable()
            .Where(x => x.Code == code && !x.IsDeleted);

        return await customerQuery
            .ProjectTo<CustomerDto>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync();
    }

    public async Task<Guid> CreateAsync(CreateCustomerDto dto)
    {
        var code = dto.Code.Trim();

        var codeExists = await _unit.Customers.ExistsAsync(x => x.Code == code && !x.IsDeleted);
        if (codeExists)
            throw new InvalidOperationException("Customer code already exists.");

        var customerDetails = _mapper.Map<CustomerDetails>(dto) with { Code = code };
        var customer = _unit.Customers.CreateCustomer(customerDetails);
        await _unit.Customers.AddAsync(customer);

        await _unit.SaveAsync();

        return customer.Id;
    }

    public async Task UpdateAsync(UpdateCustomerDto dto)
    {
        var customer = await _unit.Customers.GetByIdAsync(dto.Id);
        if (customer == null || customer.IsDeleted)
            throw new InvalidOperationException("Customer not found.");

        var code = dto.Code.Trim();
        var codeExists = await _unit.Customers.ExistsAsync(x => x.Id != dto.Id && x.Code == code && !x.IsDeleted);
        if (codeExists)
            throw new InvalidOperationException("Customer code already exists.");

        var customerDetails = _mapper.Map<CustomerDetails>(dto) with { Code = code };
        _unit.Customers.UpdateCustomer(customer, customerDetails);
        await _unit.SaveAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var customer = await _unit.Customers.GetByIdAsync(id);
        if (customer == null || customer.IsDeleted)
            return;

        var hasInvoices = await _unit.SalesInvoices.ExistsAsync(x => x.CustomerId == id && !x.IsDeleted);
        if (hasInvoices)
            throw new InvalidOperationException("Cannot delete customer with existing sales invoices.");

        _unit.Customers.DeleteCustomer(customer);
        await _unit.SaveAsync();
    }
}

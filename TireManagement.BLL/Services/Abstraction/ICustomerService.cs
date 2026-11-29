using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TireManagement.BLL.VModels.Customers;

namespace TireManagement.BLL.Services.Abstraction;

public interface ICustomerService
{
    Task<IEnumerable<CustomerDto>> GetAllAsync();

    Task<CustomerDto?> GetByIdAsync(Guid id);

    Task<CustomerDto?> GetByCodeAsync(string code);

    Task<Guid> CreateAsync(CreateCustomerDto dto);

    Task UpdateAsync(UpdateCustomerDto dto);

    Task DeleteAsync(Guid id);
}

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TireManagement.BLL.VModels.Customers;
using TireManagement.DAL.Entities.Customers;

namespace TireManagement.BLL.Services.Abstraction;

public interface ICustomerPaymentService
{
    Task<Guid> CreateAsync(CustomerPaymentCreateDto dto);

    Task PostAsync(Guid id);

    Task CancelAsync(Guid id);

    Task<CustomerPayment?> GetByIdAsync(Guid id);

    Task<IEnumerable<CustomerPaymentDto>> GetAllAsync();
}

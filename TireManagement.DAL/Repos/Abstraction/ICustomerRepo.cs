using TireManagement.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.Customers;

namespace TireManagement.DAL.Repos.Abstraction
{
    public interface ICustomerRepo : IGenericRepository<Customer>
    {
        Customer CreateCustomer(CustomerDetails details);
        void UpdateCustomer(Customer customer, CustomerDetails details);
        void DeleteCustomer(Customer customer);
        Task<Customer?> GetByCodeAsync(string code);
        Task<bool> CodeExistsAsync(string code, Guid? excludeId = null);
        Task<IEnumerable<Customer>> GetActiveAsync();
        Task<Customer?> GetWithTransactionsAsync(Guid id);
    }
}

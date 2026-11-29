using TireManagement.DAL.Entities;
using System;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.Customers;

namespace TireManagement.DAL.Repos.Abstraction
{
    public interface ICustomerPaymentRepo : IGenericRepository<CustomerPayment>
    {
        Task<CustomerPayment?> GetWithDetailsAsync(Guid id);
    }
}

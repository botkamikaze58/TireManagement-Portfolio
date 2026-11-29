using TireManagement.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.Customers;

namespace TireManagement.DAL.Repos.Abstraction
{
    public interface ICustomerTransactionRepo : IGenericRepository<CustomerTransaction>
    {
        Task<IEnumerable<CustomerTransaction>> GetStatementAsync(Guid customerId, Guid currencyId, DateTime? fromDate, DateTime? toDate);
    }
}

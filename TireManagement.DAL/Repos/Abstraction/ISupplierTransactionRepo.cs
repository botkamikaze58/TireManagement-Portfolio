using TireManagement.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.Suppliers;

namespace TireManagement.DAL.Repos.Abstraction
{
    public interface ISupplierTransactionRepo : IGenericRepository<SupplierTransaction>
    {
        Task<IEnumerable<SupplierTransaction>> GetStatementAsync(Guid supplierId, Guid currencyId, DateTime? fromDate, DateTime? toDate);
    }
}

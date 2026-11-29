using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Suppliers;

namespace TireManagement.DAL.Repos.Abstraction
{
    public interface ISupplierRepo : IGenericRepository<Supplier>
    {
        Supplier CreateSupplier(SupplierDetails details);
        void UpdateSupplier(Supplier supplier, SupplierDetails details);
        void DeleteSupplier(Supplier supplier);
        Task<IEnumerable<Supplier>> GetActiveAsync();
        Task<Supplier?> GetWithCurrencyAsync(Guid id);
    }
}

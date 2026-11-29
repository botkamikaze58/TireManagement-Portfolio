using TireManagement.DAL.Entities;
using System;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.Suppliers;

namespace TireManagement.DAL.Repos.Abstraction
{
    public interface ISupplierPaymentRepo : IGenericRepository<SupplierPayment>
    {
        Task<SupplierPayment?> GetWithDetailsAsync(Guid id);
    }
}

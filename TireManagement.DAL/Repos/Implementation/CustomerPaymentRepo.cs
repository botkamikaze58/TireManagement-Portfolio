using TireManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Customers;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.DAL.Repos.Implementation
{
    public class CustomerPaymentRepo : GenericRepository<CustomerPayment>, ICustomerPaymentRepo
    {
        public CustomerPaymentRepo(ApplicationDbContext context) : base(context) { }

        public async Task<CustomerPayment?> GetWithDetailsAsync(Guid id)
        {
            return await _dbSet
                .Include(p => p.Customer)
                .Include(p => p.Currency)
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);
        }
    }
}

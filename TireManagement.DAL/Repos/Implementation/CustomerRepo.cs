using TireManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Customers;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.DAL.Repos.Implementation
{
    public class CustomerRepo : GenericRepository<Customer>, ICustomerRepo
    {
        public CustomerRepo(ApplicationDbContext context) : base(context) { }

        public Customer CreateCustomer(CustomerDetails details)
        {
            var customer = new Customer();
            
            customer.Create(details);
            return customer;
        }

        public void UpdateCustomer(Customer customer, CustomerDetails details)
        {
            customer.Update(details);
        }

        public void DeleteCustomer(Customer customer)
        {
            customer.Delete();
            _dbSet.Remove(customer);
        }

        public async Task<Customer?> GetByCodeAsync(string code)
        {
            return await _dbSet.FirstOrDefaultAsync(c => c.Code == code && !c.IsDeleted);
        }

        public async Task<bool> CodeExistsAsync(string code, Guid? excludeId = null)
        {
            return await _dbSet.AnyAsync(c => c.Code == code && (!excludeId.HasValue || c.Id != excludeId.Value) && !c.IsDeleted);
        }

        public async Task<IEnumerable<Customer>> GetActiveAsync()
        {
            return await _dbSet.Where(c => c.IsActive && !c.IsDeleted).ToListAsync();
        }

        public async Task<Customer?> GetWithTransactionsAsync(Guid id)
        {
            return await _dbSet
                .Include(c => c.Transactions)
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
        }
    }
}

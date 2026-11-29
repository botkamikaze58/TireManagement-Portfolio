using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace TireManagement.DAL.Repos.Abstraction
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(Guid id);

        Task<IEnumerable<T>> GetAllAsync();

        Task<IEnumerable<T>> FindByConditionAsync(Expression<Func<T, bool>> condition);

        Task<bool> ExistsAsync(Expression<Func<T, bool>> condition);

        Task AddAsync(T entity);

        void Update(T entity);

        void Delete(T entity);

        IQueryable<T> GetQueryable();
    }
}

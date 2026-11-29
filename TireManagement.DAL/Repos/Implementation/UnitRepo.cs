using TireManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities.Products;
using TireManagement.DAL.Entities.Units;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.DAL.Repos.Implementation
{
    public class UnitRepo : GenericRepository<Unit>, IUnitRepo
    {
        public UnitRepo(ApplicationDbContext context) : base(context) { }

        public Unit CreateUnit(UnitDetails details)
        {
            var unit = new Unit();
            unit.Create(details);
            return unit;
        }

        public void UpdateUnit(Unit unit, UnitDetails details)
        {
            unit.Update(details);
        }

        public void DeleteUnit(Unit unit)
        {
            unit.Delete();
            Delete(unit); // Let the DbContext apply the standard soft-delete audit fields.
        }

        public async Task<IEnumerable<Unit>> GetActiveAsync()
        {
            return await _dbSet.Where(u => u.IsActive && !u.IsDeleted).ToListAsync();
        }

        public async Task<bool> CodeExistsAsync(string code, Guid? excludeId = null)
        {
            return await _dbSet.AnyAsync(u => u.Code == code && (!excludeId.HasValue || u.Id != excludeId.Value) && !u.IsDeleted);
        }
    }
}

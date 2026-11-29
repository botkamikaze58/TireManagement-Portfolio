using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Units;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TireManagement.DAL.Entities.Products;

namespace TireManagement.DAL.Repos.Abstraction
{
    public interface IUnitRepo : IGenericRepository<Unit>
    {
        Unit CreateUnit(UnitDetails details);
        void UpdateUnit(Unit unit, UnitDetails details);
        void DeleteUnit(Unit unit);
        Task<IEnumerable<Unit>> GetActiveAsync();
        Task<bool> CodeExistsAsync(string code, Guid? excludeId = null);
    }
}

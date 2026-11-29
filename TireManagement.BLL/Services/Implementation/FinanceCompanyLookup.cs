using Microsoft.EntityFrameworkCore;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.BLL.Services.Implementation;

internal static class FinanceCompanyLookup
{
    public static async Task<Guid> GetCompanyIdAsync(IUnitOfWork unit)
    {
        var companyIds = await unit.Companies.GetQueryable()
            .Where(company => !company.IsDeleted)
            .Select(company => company.Id)
            .Take(2)
            .ToListAsync();

        if (companyIds.Count == 0)
        {
            throw new InvalidOperationException("Set up your company in Company settings before using finance.");
        }

        if (companyIds.Count > 1)
        {
            throw new InvalidOperationException("Finance requires one company. Resolve the extra company records in Company settings first.");
        }

        return companyIds[0];
    }
}

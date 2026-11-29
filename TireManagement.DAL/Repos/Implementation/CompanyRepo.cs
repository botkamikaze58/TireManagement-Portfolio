using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using TireManagement.DAL.Database;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Companies;
using TireManagement.DAL.Repos.Abstraction;

namespace TireManagement.DAL.Repos.Implementation
{
    public class CompanyRepo : GenericRepository<Company>, ICompanyRepo
    {
        public CompanyRepo(ApplicationDbContext context) : base(context) { }

        public Company CreateCompany(CompanyDetails details)
        {
            var company = new Company();
            company.Create(details);
            return company;
        }

        public void UpdateCompany(Company company, CompanyDetails details)
        {
            company.Update(details);
        }

        public void DeleteCompany(Company company)
        {
            company.Delete();
        }

        public async Task<Company?> GetCompanyProfileAsync()
        {
            return await _dbSet.FirstOrDefaultAsync();
        }
    }
}

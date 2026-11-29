using System.Threading.Tasks;
using TireManagement.DAL.Entities;
using TireManagement.DAL.Entities.Companies;

namespace TireManagement.DAL.Repos.Abstraction
{
    public interface ICompanyRepo : IGenericRepository<Company>
    {
        Company CreateCompany(CompanyDetails details);
        void UpdateCompany(Company company, CompanyDetails details);
        void DeleteCompany(Company company);
        Task<Company?> GetCompanyProfileAsync();
    }
}

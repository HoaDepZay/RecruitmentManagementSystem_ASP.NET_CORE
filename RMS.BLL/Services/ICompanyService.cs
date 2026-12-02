using System.Threading.Tasks;
using RMS.BLL.DTOs;

namespace RMS.BLL.Services
{
    public interface ICompanyService
    {
        bool CanPostJob(int companyId, out string errorMessage);
        Task<CompanyProfileDto> GetCompanyProfileAsync(int companyId);
        Task<ServiceResultDto> CreateCompanyProfileAsync(int userId, SaveCompanyProfileDto dto);
        Task<ServiceResultDto> UpdateCompanyProfileAsync(int companyId, int userId, SaveCompanyProfileDto dto);
        Task<EmployerDashboardDto> GetEmployerDashboardAsync(int companyId);
    }
}

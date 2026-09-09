using RMS.BLL.DTOs;

namespace RMS.BLL.Services
{
    public interface ICompanyService
    {
        bool CanPostJob(string companyId, out string errorMessage);
    }
}

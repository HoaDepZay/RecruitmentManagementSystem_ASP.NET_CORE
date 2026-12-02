using System.Collections.Generic;
using System.Threading.Tasks;
using RMS.BLL.DTOs;

namespace RMS.BLL.Services
{
    public interface IApplicationService
    {
        // Phía Ứng viên (Candidate)
        Task<ServiceResultDto> ApplyJobAsync(ApplyJobDto dto, int candidateUserId);
        Task<List<CandidateApplicationHistoryDto>> GetCandidateApplicationsAsync(int candidateUserId);
        Task<ServiceResultDto> ToggleSaveJobAsync(int jobId, int candidateUserId);

        // Phía Nhà tuyển dụng (Employer ATS)
        Task<List<JobApplicationItemDto>> GetJobApplicationsAsync(int jobId, int companyId, string statusFilter = null);
        Task<List<JobApplicationItemDto>> GetCompanyApplicationsAsync(int companyId, int? jobId = null, string statusFilter = null, string keyword = null);
        Task<JobApplicationItemDto> GetApplicationDetailAsync(int applicationId, int companyId, int userId);
        Task<ServiceResultDto> UpdateApplicationStatusAsync(UpdateApplicationStatusDto dto, int companyId, int userId);
        Task<ServiceResultDto> UpdateEmployerNoteAsync(int applicationId, int companyId, string employerNote);
    }
}

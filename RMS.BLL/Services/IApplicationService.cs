using System.Collections.Generic;
using RMS.BLL.DTOs;

namespace RMS.BLL.Services
{
    public interface IApplicationService
    {
        // G?i Application (Kèm check Rule)
        bool ApplyForJob(ApplicationDTO applicationDto, out string errorMessage);
        
        // C?p nh?t tr?ng thái
        bool UpdateStatus(string applicationId, string newStatus);
    }
}

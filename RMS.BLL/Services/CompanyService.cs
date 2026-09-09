using System.Linq;
using RMS.Core.Interfaces;

namespace RMS.BLL.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CompanyService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // BR-E01: Ph?i có Company Profile du?c duy?t m?i dang tin
        public bool CanPostJob(string companyId, out string errorMessage)
        {
            errorMessage = string.Empty;
            var company = _unitOfWork.Companies.GetById(companyId);
            
            if (company == null)
            {
                errorMessage = "Không tìm th?y h? so công ty.";
                return false;
            }

            if (company.ApprovalStatus != "APPROVED")
            {
                errorMessage = "Công ty c?a b?n chua du?c phê duy?t. Vui lòng ch? Admin ki?m duy?t d? có th? dang tin.";
                return false;
            }

            return true;
        }
    }
}

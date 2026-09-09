using System;
using System.Linq;
using RMS.Core.Entities;
using RMS.Core.Interfaces;
using RMS.BLL.DTOs;

namespace RMS.BLL.Services
{
    public class ApplicationService : IApplicationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ApplicationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public bool ApplyForJob(ApplicationDTO dto, out string errorMessage)
        {
            errorMessage = string.Empty;

            // L?y thông tin Job
            var job = _unitOfWork.Jobs.GetById(dto.JobId);
            if (job == null)
            {
                errorMessage = "Công vi?c không t?n t?i.";
                return false;
            }

            // BR-C02: Ki?m tra tr?ng thái tin (Không th? n?p n?u Expired ho?c Closed)
            if (job.Status != "Published" || (job.Deadline.HasValue && job.Deadline.Value < DateTime.Now.Date))
            {
                errorMessage = "Công vi?c này dã h?t h?n ho?c dã dóng, không th? ?ng tuy?n.";
                return false;
            }

            // BR-C01: Không trùng l?p ?ng tuy?n
            // C?n ki?m tra xem CvId này (ho?c User ch?a CvId này) dã ?ng tuy?n vào JobId này chua
            // Gi? s? 1 ?ng viên ch? có th? ?ng tuy?n 1 l?n b?ng b?t k? CV nào
            var cv = _unitOfWork.CVs.GetById(dto.CvId);
            if (cv == null) 
            {
                errorMessage = "CV không h?p l?.";
                return false;
            }
            
            var existingApplication = _unitOfWork.Applications
                .Find(a => a.JobId == dto.JobId && a.CV.ProfileId == cv.ProfileId)
                .FirstOrDefault();

            if (existingApplication != null)
            {
                errorMessage = "B?n dã ?ng tuy?n vào công vi?c này r?i.";
                return false;
            }

            // T?o m?i Application
            var newApp = new Application
            {
                ApplicationId = Guid.NewGuid().ToString(),
                JobId = dto.JobId,
                CvId = dto.CvId,
                CoverLetter = dto.CoverLetter,
                Status = "PENDING",
                AppliedAt = DateTime.Now
            };

            _unitOfWork.Applications.Add(newApp);
            _unitOfWork.Complete();

            return true;
        }

        public bool UpdateStatus(string applicationId, string newStatus)
        {
            var application = _unitOfWork.Applications.GetById(applicationId);
            if (application != null)
            {
                application.Status = newStatus;
                _unitOfWork.Applications.Update(application);
                _unitOfWork.Complete();
                return true;
            }
            return false;
        }
    }
}

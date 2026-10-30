using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RMS.BLL.DTOs;
using RMS.Core.Entities;
using RMS.Core.Interfaces;

namespace RMS.BLL.Services
{
    /// <summary>
    /// Service quản lý Job Alerts (Thông báo việc làm tự động).
    /// Xử lý nghiệp vụ UC-C05.
    /// </summary>
    public class JobAlertService : IJobAlertService
    {
        private readonly IUnitOfWork _unitOfWork;

        // Giới hạn tối đa alerts đang active / ứng viên (BR-C01)
        private const int MaxActiveAlerts = 5;

        public JobAlertService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        /// <inheritdoc/>
        public async Task<List<JobAlertDto>> GetAlertsForCandidateAsync(int candidateId)
        {
            var alerts = _unitOfWork.CandidateJobAlerts.GetAll()
                .Where(a => a.CandidateId == candidateId)
                .OrderByDescending(a => a.CreatedAt)
                .ToList();

            var result = new List<JobAlertDto>();
            foreach (var a in alerts)
            {
                string categoryName = null;
                if (a.CategoryId.HasValue)
                {
                    var cat = _unitOfWork.Categories.GetById(a.CategoryId.Value);
                    categoryName = cat?.Name;
                }

                string locationName = null;
                if (a.LocationId.HasValue)
                {
                    var loc = _unitOfWork.Locations.GetById(a.LocationId.Value);
                    locationName = loc?.Name;
                }

                result.Add(new JobAlertDto
                {
                    Id = a.Id,
                    CandidateId = a.CandidateId,
                    AlertName = a.AlertName,
                    Keywords = a.Keywords,
                    CategoryId = a.CategoryId,
                    CategoryName = categoryName,
                    LocationId = a.LocationId,
                    LocationName = locationName,
                    SalaryMin = a.SalaryMin,
                    SalaryMax = a.SalaryMax,
                    JobType = a.JobType,
                    IsActive = a.IsActive,
                    CreatedAt = a.CreatedAt
                });
            }

            return result;
        }

        /// <inheritdoc/>
        public async Task<ServiceResultDto> CreateAlertAsync(int candidateId, CreateJobAlertDto dto)
        {
            // Kiểm tra ứng viên tồn tại
            var candidate = _unitOfWork.Candidates.GetById(candidateId);
            if (candidate == null || candidate.IsDeleted)
            {
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy hồ sơ ứng viên." };
            }

            // BR-C01: Tối đa 5 alerts đang active
            var activeCount = _unitOfWork.CandidateJobAlerts.GetAll()
                .Count(a => a.CandidateId == candidateId && a.IsActive);

            if (activeCount >= MaxActiveAlerts)
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = $"Bạn đã đạt giới hạn tối đa {MaxActiveAlerts} job alerts đang hoạt động. Vui lòng tắt hoặc xóa alert cũ trước khi tạo mới."
                };
            }

            // BR-C03: Ít nhất 1 tiêu chí lọc phải được điền
            bool hasAtLeastOneCriteria =
                !string.IsNullOrWhiteSpace(dto.Keywords) ||
                dto.CategoryId.HasValue ||
                dto.LocationId.HasValue ||
                dto.SalaryMin.HasValue ||
                dto.SalaryMax.HasValue ||
                !string.IsNullOrWhiteSpace(dto.JobType);

            if (!hasAtLeastOneCriteria)
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Vui lòng điền ít nhất 1 tiêu chí lọc (từ khóa, ngành, địa điểm, mức lương hoặc loại hình công việc)."
                };
            }

            // Validate JobType nếu có
            var validJobTypes = new[] { "FULL_TIME", "PART_TIME", "REMOTE" };
            if (!string.IsNullOrWhiteSpace(dto.JobType) && !validJobTypes.Contains(dto.JobType.ToUpper()))
            {
                return new ServiceResultDto
                {
                    Success = false,
                    Message = "Loại hình công việc không hợp lệ. Chọn: FULL_TIME, PART_TIME, hoặc REMOTE."
                };
            }

            var alert = new CandidateJobAlert
            {
                CandidateId = candidateId,
                AlertName = dto.AlertName.Trim(),
                Keywords = dto.Keywords?.Trim(),
                CategoryId = dto.CategoryId,
                LocationId = dto.LocationId,
                SalaryMin = dto.SalaryMin,
                SalaryMax = dto.SalaryMax,
                JobType = string.IsNullOrWhiteSpace(dto.JobType) ? null : dto.JobType.ToUpper().Trim(),
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _unitOfWork.CandidateJobAlerts.Add(alert);
            _unitOfWork.Complete();

            return new ServiceResultDto { Success = true, Message = "Tạo job alert thành công.", Data = alert.Id };
        }

        /// <inheritdoc/>
        public async Task<ServiceResultDto> ToggleAlertAsync(int alertId, int candidateId)
        {
            var alert = _unitOfWork.CandidateJobAlerts.GetById(alertId);
            if (alert == null || alert.CandidateId != candidateId)
            {
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy job alert." };
            }

            // Nếu muốn bật lại, kiểm tra giới hạn 5 alerts
            if (!alert.IsActive)
            {
                var activeCount = _unitOfWork.CandidateJobAlerts.GetAll()
                    .Count(a => a.CandidateId == candidateId && a.IsActive);

                if (activeCount >= MaxActiveAlerts)
                {
                    return new ServiceResultDto
                    {
                        Success = false,
                        Message = $"Bạn đã đạt giới hạn tối đa {MaxActiveAlerts} job alerts đang hoạt động."
                    };
                }
            }

            alert.IsActive = !alert.IsActive;
            _unitOfWork.CandidateJobAlerts.Update(alert);
            _unitOfWork.Complete();

            var statusText = alert.IsActive ? "bật" : "tắt";
            return new ServiceResultDto
            {
                Success = true,
                Message = $"Đã {statusText} job alert \"{alert.AlertName}\".",
                Data = alert.IsActive
            };
        }

        /// <inheritdoc/>
        public async Task<ServiceResultDto> DeleteAlertAsync(int alertId, int candidateId)
        {
            var alert = _unitOfWork.CandidateJobAlerts.GetById(alertId);
            if (alert == null || alert.CandidateId != candidateId)
            {
                return new ServiceResultDto { Success = false, Message = "Không tìm thấy job alert." };
            }

            _unitOfWork.CandidateJobAlerts.Remove(alert);
            _unitOfWork.Complete();

            return new ServiceResultDto { Success = true, Message = "Đã xóa job alert thành công." };
        }

        /// <inheritdoc/>
        public async Task ProcessJobAlertsAsync(int jobId)
        {
            // Lấy thông tin job mới
            var job = _unitOfWork.Jobs.GetById(jobId);
            if (job == null || job.IsDeleted || job.Status != "PUBLISHED") return;

            // Lấy categories và locations của job
            var jobCategoryIds = _unitOfWork.JobCategories.GetAll()
                .Where(jc => jc.JobId == jobId)
                .Select(jc => jc.CategoryId)
                .ToList();

            var jobLocationIds = _unitOfWork.JobLocations.GetAll()
                .Where(jl => jl.JobId == jobId)
                .Select(jl => jl.LocationId)
                .ToList();

            // Lấy tất cả alerts đang active
            var activeAlerts = _unitOfWork.CandidateJobAlerts.GetAll()
                .Where(a => a.IsActive)
                .ToList();

            foreach (var alert in activeAlerts)
            {
                if (!MatchesAlert(job, alert, jobCategoryIds, jobLocationIds)) continue;

                // Lấy UserId của ứng viên để gửi notification
                var candidate = _unitOfWork.Candidates.GetById(alert.CandidateId);
                if (candidate == null || candidate.IsDeleted) continue;

                // Tạo in-app notification
                var company = _unitOfWork.Companies.GetById(job.CompanyId);
                var notification = new Notification
                {
                    UserId = candidate.UserId,
                    Title = $"Có việc làm mới phù hợp với alert \"{alert.AlertName}\"",
                    Content = $"Vị trí \"{job.Title}\" tại {company?.CompanyName} vừa được đăng và khớp với tiêu chí tìm kiếm của bạn.",
                    IsRead = false,
                    CreatedAt = DateTime.Now
                };

                _unitOfWork.Notifications.Add(notification);
            }

            _unitOfWork.Complete();
        }

        /// <summary>Kiểm tra xem job có khớp với tiêu chí của alert không (AND logic)</summary>
        private bool MatchesAlert(
            Job job,
            CandidateJobAlert alert,
            List<int> jobCategoryIds,
            List<int> jobLocationIds)
        {
            // Match Keywords (OR: title hoặc description)
            if (!string.IsNullOrWhiteSpace(alert.Keywords))
            {
                var kw = alert.Keywords.ToLower();
                bool keywordMatch =
                    (job.Title != null && job.Title.ToLower().Contains(kw)) ||
                    (job.JobDescription != null && job.JobDescription.ToLower().Contains(kw));
                if (!keywordMatch) return false;
            }

            // Match Category
            if (alert.CategoryId.HasValue)
            {
                if (!jobCategoryIds.Contains(alert.CategoryId.Value)) return false;
            }

            // Match Location
            if (alert.LocationId.HasValue)
            {
                if (!jobLocationIds.Contains(alert.LocationId.Value)) return false;
            }

            // Match JobType
            if (!string.IsNullOrWhiteSpace(alert.JobType))
            {
                if (job.JobType == null || !job.JobType.Equals(alert.JobType, StringComparison.OrdinalIgnoreCase))
                    return false;
            }

            // Match Salary (khoảng lương của job phải giao với khoảng alert)
            if (alert.SalaryMin.HasValue || alert.SalaryMax.HasValue)
            {
                // Nếu job thỏa thuận lương thì không match salary range
                if (job.IsSalaryAgreement) return false;

                var jobMin = job.SalaryMin ?? 0;
                var jobMax = job.SalaryMax ?? decimal.MaxValue;
                var alertMin = alert.SalaryMin ?? 0;
                var alertMax = alert.SalaryMax ?? decimal.MaxValue;

                // Không giao nhau nếu: jobMax < alertMin hoặc jobMin > alertMax
                if (jobMax < alertMin || jobMin > alertMax) return false;
            }

            return true;
        }
    }
}

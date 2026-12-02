using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RMS.BLL.DTOs;
using RMS.Core.Entities;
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

        // BR-E01: Phải có Company Profile được duyệt mới đăng tin
        public bool CanPostJob(int companyId, out string errorMessage)
        {
            errorMessage = string.Empty;
            var company = _unitOfWork.Companies.GetById(companyId);

            if (company == null || company.IsDeleted)
            {
                errorMessage = "Không tìm thấy hồ sơ công ty.";
                return false;
            }

            if (company.Status != "APPROVED")
            {
                errorMessage = "Công ty của bạn chưa được phê duyệt. Vui lòng chờ Admin kiểm duyệt để có thể đăng tin.";
                return false;
            }

            return true;
        }

        public Task<CompanyProfileDto> GetCompanyProfileAsync(int companyId)
        {
            var company = _unitOfWork.Companies.GetById(companyId);
            if (company == null || company.IsDeleted)
            {
                return Task.FromResult<CompanyProfileDto>(null);
            }

            return Task.FromResult(new CompanyProfileDto
            {
                Id = company.Id,
                CompanyName = company.CompanyName,
                TaxCode = company.TaxCode,
                Address = company.Address,
                Website = company.Website,
                Phone = company.Phone,
                ContactName = company.ContactName,
                LogoUrl = company.LogoUrl,
                BusinessLicenseUrl = company.BusinessLicenseUrl,
                Status = company.Status,
                RejectionReason = company.RejectionReason,
                CreatedAt = company.CreatedAt,
                UpdatedAt = company.UpdatedAt
            });
        }

        // UC-E01: Khai báo hồ sơ doanh nghiệp mới
        public Task<ServiceResultDto> CreateCompanyProfileAsync(int userId, SaveCompanyProfileDto dto)
        {
            if (dto == null)
            {
                return Task.FromResult(new ServiceResultDto { Success = false, Message = "Dữ liệu hồ sơ công ty không hợp lệ." });
            }

            var existingMembership = _unitOfWork.CompanyMembers.GetAll()
                .FirstOrDefault(m => m.UserId == userId);
            if (existingMembership != null)
            {
                return Task.FromResult(new ServiceResultDto { Success = false, Message = "Tài khoản của bạn đã thuộc về một doanh nghiệp." });
            }

            if (string.IsNullOrWhiteSpace(dto.BusinessLicenseUrl))
            {
                return Task.FromResult(new ServiceResultDto { Success = false, Message = "Vui lòng tải lên Giấy phép kinh doanh (bắt buộc)." });
            }

            var company = new Company
            {
                CompanyName = dto.CompanyName.Trim(),
                TaxCode = dto.TaxCode.Trim(),
                Address = dto.Address.Trim(),
                Website = dto.Website?.Trim(),
                Phone = dto.Phone?.Trim(),
                ContactName = dto.ContactName?.Trim(),
                LogoUrl = dto.LogoUrl?.Trim(),
                BusinessLicenseUrl = dto.BusinessLicenseUrl.Trim(),
                Status = "PENDING",
                IsDeleted = false,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            _unitOfWork.Companies.Add(company);
            _unitOfWork.Complete();

            _unitOfWork.CompanyMembers.Add(new CompanyMember
            {
                CompanyId = company.Id,
                UserId = userId,
                CompanyRole = "ADMIN",
                JoinedAt = DateTime.Now
            });
            _unitOfWork.Complete();

            return Task.FromResult(new ServiceResultDto
            {
                Success = true,
                Message = "Đã khai báo hồ sơ doanh nghiệp thành công! Hồ sơ đang ở trạng thái chờ Admin xét duyệt.",
                Data = company.Id
            });
        }

        // UC-E02: Cập nhật hồ sơ doanh nghiệp (chỉ ADMIN mới được phép theo RBAC)
        public Task<ServiceResultDto> UpdateCompanyProfileAsync(int companyId, int userId, SaveCompanyProfileDto dto)
        {
            var membership = _unitOfWork.CompanyMembers.GetAll()
                .FirstOrDefault(m => m.CompanyId == companyId && m.UserId == userId);

            if (membership == null || membership.CompanyRole != "ADMIN")
            {
                return Task.FromResult(new ServiceResultDto
                {
                    Success = false,
                    Message = "Chỉ Quản trị viên doanh nghiệp (ADMIN) mới có quyền cập nhật hồ sơ công ty."
                });
            }

            var company = _unitOfWork.Companies.GetById(companyId);
            if (company == null || company.IsDeleted)
            {
                return Task.FromResult(new ServiceResultDto { Success = false, Message = "Không tìm thấy hồ sơ doanh nghiệp." });
            }

            company.CompanyName = dto.CompanyName.Trim();
            company.TaxCode = dto.TaxCode.Trim();
            company.Address = dto.Address.Trim();
            company.Website = dto.Website?.Trim();
            company.Phone = dto.Phone?.Trim();
            company.ContactName = dto.ContactName?.Trim();

            if (!string.IsNullOrWhiteSpace(dto.LogoUrl))
            {
                company.LogoUrl = dto.LogoUrl.Trim();
            }

            if (!string.IsNullOrWhiteSpace(dto.BusinessLicenseUrl))
            {
                company.BusinessLicenseUrl = dto.BusinessLicenseUrl.Trim();
            }

            // Nếu doanh nghiệp từng bị từ chối và cập nhật lại hồ sơ, tự chuyển lại PENDING để Admin duyệt lại
            if (company.Status == "REJECTED")
            {
                company.Status = "PENDING";
                company.RejectionReason = null;
            }

            company.UpdatedAt = DateTime.Now;
            _unitOfWork.Companies.Update(company);
            _unitOfWork.Complete();

            return Task.FromResult(new ServiceResultDto
            {
                Success = true,
                Message = "Cập nhật hồ sơ doanh nghiệp thành công!"
            });
        }

        // UC-E14: Dashboard thống kê NTD
        public Task<EmployerDashboardDto> GetEmployerDashboardAsync(int companyId)
        {
            var company = _unitOfWork.Companies.GetById(companyId);
            var dashboard = new EmployerDashboardDto
            {
                CompanyName = company?.CompanyName ?? "Doanh nghiệp",
                CompanyStatus = company?.Status ?? "PENDING"
            };

            if (company == null || company.IsDeleted)
            {
                return Task.FromResult(dashboard);
            }

            var jobs = _unitOfWork.Jobs.GetAll()
                .Where(j => j.CompanyId == companyId && !j.IsDeleted)
                .ToList();

            var jobIds = jobs.Select(j => j.Id).ToList();
            var jobsById = jobs.ToDictionary(j => j.Id);

            foreach (var j in jobs)
            {
                var effectiveStatus = (j.Status == "PUBLISHED" && j.Deadline.Date < DateTime.Today) ? "EXPIRED" : j.Status;
                if (effectiveStatus == "PUBLISHED") dashboard.OpenJobsCount++;
                else if (effectiveStatus == "CLOSED") dashboard.ClosedJobsCount++;
                else dashboard.ExpiredJobsCount++;
            }
            dashboard.TotalJobsCount = jobs.Count;

            var applications = _unitOfWork.Applications.GetAll()
                .Where(a => jobIds.Contains(a.JobId) && !a.IsDeleted)
                .ToList();

            var now = DateTime.Now;
            var monthStart = new DateTime(now.Year, now.Month, 1);

            dashboard.TotalApplicationsCount = applications.Count;
            dashboard.MonthlyApplicationsCount = applications.Count(a => a.AppliedAt >= monthStart);
            dashboard.PendingCount = applications.Count(a => a.Status == "PENDING");
            dashboard.ViewedCount = applications.Count(a => a.Status == "VIEWED");
            dashboard.InterviewCount = applications.Count(a => a.Status == "INTERVIEW");
            dashboard.RejectedCount = applications.Count(a => a.Status == "REJECTED");
            dashboard.InterviewConversionRate = applications.Count > 0
                ? Math.Round((double)dashboard.InterviewCount * 100.0 / applications.Count, 1)
                : 0;

            dashboard.TeamMembersCount = _unitOfWork.CompanyMembers.GetAll()
                .Count(m => m.CompanyId == companyId);

            // Biểu đồ lượng nộp đơn 14 ngày gần nhất
            var startDay = DateTime.Today.AddDays(-13);
            for (int i = 0; i < 14; i++)
            {
                var day = startDay.AddDays(i);
                dashboard.DailyLabels.Add(day.ToString("dd/MM"));
                dashboard.DailyCounts.Add(applications.Count(a => a.AppliedAt.Date == day));
            }

            // Top 5 tin tuyển dụng hiệu quả nhất
            dashboard.TopJobs = jobs
                .Select(j =>
                {
                    var jApps = applications.Where(a => a.JobId == j.Id).ToList();
                    var interviews = jApps.Count(a => a.Status == "INTERVIEW");
                    var effectiveStatus = (j.Status == "PUBLISHED" && j.Deadline.Date < DateTime.Today) ? "EXPIRED" : j.Status;
                    return new TopJobStatDto
                    {
                        JobId = j.Id,
                        Title = j.Title,
                        Status = effectiveStatus,
                        Deadline = j.Deadline,
                        TotalApplicants = jApps.Count,
                        InterviewCount = interviews,
                        ConversionRate = jApps.Count > 0 ? Math.Round((double)interviews * 100.0 / jApps.Count, 1) : 0
                    };
                })
                .OrderByDescending(x => x.TotalApplicants)
                .ThenByDescending(x => x.InterviewCount)
                .Take(5)
                .ToList();

            // 6 hồ sơ mới nộp gần đây nhất
            var recentApps = applications.OrderByDescending(a => a.AppliedAt).Take(6).ToList();
            var candIds = recentApps.Select(a => a.CandidateId).Distinct().ToList();
            var candidates = _unitOfWork.Candidates.GetAll()
                .Where(c => candIds.Contains(c.Id))
                .ToDictionary(c => c.Id);

            foreach (var a in recentApps)
            {
                candidates.TryGetValue(a.CandidateId, out var cand);
                jobsById.TryGetValue(a.JobId, out var job);

                dashboard.RecentApplications.Add(new JobApplicationItemDto
                {
                    Id = a.Id,
                    JobId = a.JobId,
                    JobTitle = job?.Title ?? "Vị trí tuyển dụng",
                    CandidateId = a.CandidateId,
                    CandidateName = cand?.FullName ?? "Ứng viên",
                    Status = a.Status,
                    AppliedAt = a.AppliedAt
                });
            }

            return Task.FromResult(dashboard);
        }
    }
}

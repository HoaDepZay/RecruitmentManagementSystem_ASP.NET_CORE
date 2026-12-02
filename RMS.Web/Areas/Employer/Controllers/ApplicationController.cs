using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.BLL.DTOs;
using RMS.BLL.Services;
using RMS.Core.Interfaces;

namespace RMS.Web.Areas.Employer.Controllers
{
    [Area("Employer")]
    [Authorize(Roles = "EMPLOYER,Employer")]
    [Route("Employer/Application/{action=Index}/{id?}")]
    [Route("Employer/Candidates/{action=Index}/{id?}")]
    public class ApplicationController : Controller
    {
        private readonly IApplicationService _applicationService;
        private readonly IUnitOfWork _unitOfWork;

        public ApplicationController(IApplicationService applicationService, IUnitOfWork unitOfWork)
        {
            _applicationService = applicationService;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? jobId = null, string status = null, string q = null)
        {
            var (userId, companyId, currentRole) = GetUserCompanyContext();
            if (companyId == 0)
            {
                ViewBag.Error = "Tài khoản của bạn chưa được liên kết với doanh nghiệp nào.";
                return View(new List<JobApplicationItemDto>());
            }

            var allApps = await _applicationService.GetCompanyApplicationsAsync(companyId, jobId, null, q);
            var filteredApps = string.IsNullOrWhiteSpace(status)
                ? allApps
                : allApps.Where(a => a.Status.Equals(status.Trim(), System.StringComparison.OrdinalIgnoreCase)).ToList();

            ViewBag.CompanyJobs = _unitOfWork.Jobs.GetAll()
                .Where(j => j.CompanyId == companyId && !j.IsDeleted)
                .OrderByDescending(j => j.CreatedAt)
                .ToList();

            ViewBag.SelectedJobId = jobId;
            ViewBag.SelectedStatus = status ?? "";
            ViewBag.SearchQuery = q ?? "";
            ViewBag.CurrentRole = currentRole;

            ViewBag.TotalCount = allApps.Count;
            ViewBag.PendingCount = allApps.Count(a => a.Status == "PENDING");
            ViewBag.ViewedCount = allApps.Count(a => a.Status == "VIEWED");
            ViewBag.InterviewCount = allApps.Count(a => a.Status == "INTERVIEW");
            ViewBag.RejectedCount = allApps.Count(a => a.Status == "REJECTED");

            return View(filteredApps);
        }

        // UC-E08: Xem chi tiết CV (tự chuyển PENDING -> VIEWED + ghi Application_Histories + gửi thông báo)
        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            if (companyId == 0) return Unauthorized();

            var detail = await _applicationService.GetApplicationDetailAsync(id, companyId, userId);
            if (detail == null) return NotFound(new { success = false, message = "Không tìm thấy hồ sơ ứng tuyển." });

            return Json(new { success = true, data = detail });
        }

        // UC-E09 / UC-E10: Hẹn phỏng vấn hoặc Từ chối hồ sơ
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(UpdateApplicationStatusDto dto)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            if (companyId == 0)
            {
                TempData["Error"] = "Không tìm thấy thông tin doanh nghiệp.";
                return RedirectToAction(nameof(Index));
            }

            var result = await _applicationService.UpdateApplicationStatusAsync(dto, companyId, userId);
            if (result.Success) TempData["Success"] = result.Message;
            else TempData["Error"] = result.Message;

            return RedirectToAction(nameof(Index));
        }

        // UC-E11 & BR-E05: Lưu ghi chú nội bộ riêng cho Nhà tuyển dụng
        [HttpPost]
        public async Task<IActionResult> SaveNote(int applicationId, string employerNote)
        {
            var (_, companyId, _) = GetUserCompanyContext();
            if (companyId == 0) return Unauthorized();

            var result = await _applicationService.UpdateEmployerNoteAsync(applicationId, companyId, employerNote);
            return Json(new { success = result.Success, message = result.Message });
        }

        private (int userId, int companyId, string currentRole) GetUserCompanyContext()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return (0, 0, string.Empty);

            var membership = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.UserId == userId);
            if (membership == null) return (userId, 0, string.Empty);

            return (userId, membership.CompanyId, membership.CompanyRole ?? "HR_STAFF");
        }
    }
}

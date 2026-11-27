using System;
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
    public class JobController : Controller
    {
        private readonly IJobService _jobService;
        private readonly IApplicationService _applicationService;
        private readonly IUnitOfWork _unitOfWork;

        public JobController(IJobService jobService, IApplicationService applicationService, IUnitOfWork unitOfWork)
        {
            _jobService = jobService;
            _applicationService = applicationService;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string status = null)
        {
            var (userId, companyId, currentRole) = GetUserCompanyContext();
            if (companyId == 0)
            {
                ViewBag.Error = "Tài khoản của bạn chưa được liên kết với bất kỳ công ty nào.";
                return View(new System.Collections.Generic.List<EmployerJobItemDto>());
            }

            var jobs = await _jobService.GetEmployerJobsAsync(companyId, status);
            ViewBag.CurrentRole = currentRole;
            ViewBag.CurrentStatus = status;

            return View(jobs);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var (_, companyId, _) = GetUserCompanyContext();
            if (companyId == 0)
            {
                TempData["Error"] = "Tài khoản của bạn chưa được liên kết với bất kỳ công ty nào.";
                return RedirectToAction(nameof(Index));
            }

            PopulateDropdowns();
            return View(new CreateJobDto { Deadline = DateTime.Today.AddDays(30) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateJobDto dto)
        {
            var (userId, companyId, currentRole) = GetUserCompanyContext();
            if (companyId == 0)
            {
                TempData["Error"] = "Không tìm thấy thông tin công ty.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                PopulateDropdowns();
                return View(dto);
            }

            var result = await _jobService.CreateJobAsync(dto, companyId, userId);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                PopulateDropdowns();
                return View(dto);
            }

            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var (_, companyId, _) = GetUserCompanyContext();
            if (companyId == 0)
            {
                TempData["Error"] = "Tài khoản của bạn chưa được liên kết với bất kỳ công ty nào.";
                return RedirectToAction(nameof(Index));
            }

            var job = await _jobService.GetJobDetailForEditAsync(id, companyId);
            if (job == null)
            {
                TempData["Error"] = "Không tìm thấy tin tuyển dụng.";
                return RedirectToAction(nameof(Index));
            }

            PopulateDropdowns();

            var updateDto = new UpdateJobDto
            {
                Id = job.Id,
                Title = job.Title,
                LevelId = job.LevelId,
                JobType = job.JobType,
                Quantity = job.Quantity,
                Deadline = job.Deadline,
                SalaryMin = job.SalaryMin,
                SalaryMax = job.SalaryMax,
                IsSalaryAgreement = job.IsSalaryAgreement,
                JobDescription = job.JobDescription,
                Benefits = job.Benefits,
                EducationLevel = job.EducationLevel,
                ExperienceRequired = job.ExperienceRequired,
                WorkProvince = job.WorkProvince,
                WorkWard = job.WorkWard,
                CategoryIds = job.CategoryIds,
                LocationIds = job.LocationIds
            };

            return View(updateDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateJobDto dto)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            if (!ModelState.IsValid)
            {
                PopulateDropdowns();
                return View(dto);
            }

            var result = await _jobService.UpdateJobAsync(dto, companyId, userId);
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                PopulateDropdowns();
                return View(dto);
            }

            TempData["Success"] = result.Message;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangeStatus(int jobId, string newStatus)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            var result = await _jobService.ChangeJobStatusAsync(jobId, newStatus, companyId, userId);
            if (result.Success) TempData["Success"] = result.Message;
            else TempData["Error"] = result.Message;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int jobId)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            var result = await _jobService.DeleteJobAsync(jobId, companyId, userId);
            if (result.Success) TempData["Success"] = result.Message;
            else TempData["Error"] = result.Message;

            return RedirectToAction(nameof(Index));
        }

        // ==========================================
        // ATS PIPELINE: QUẢN LÝ ỨNG VIÊN CỦA JOB
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> Candidates(int id, string status = null)
        {
            var (userId, companyId, currentRole) = GetUserCompanyContext();
            var job = _unitOfWork.Jobs.GetById(id);
            if (job == null || job.CompanyId != companyId || job.IsDeleted)
            {
                TempData["Error"] = "Tin tuyển dụng không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            var candidates = await _applicationService.GetJobApplicationsAsync(id, companyId, status);

            ViewBag.Job = job;
            ViewBag.CurrentRole = currentRole;
            ViewBag.CurrentStatus = status;

            return View(candidates);
        }

        [HttpGet]
        public async Task<IActionResult> ApplicationDetail(int id)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            var detail = await _applicationService.GetApplicationDetailAsync(id, companyId, userId);
            if (detail == null) return NotFound(new { message = "Không tìm thấy hồ sơ." });

            return Json(new { success = true, data = detail });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateApplicationStatus(UpdateApplicationStatusDto dto, int jobId)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            var result = await _applicationService.UpdateApplicationStatusAsync(dto, companyId, userId);

            if (result.Success) TempData["Success"] = result.Message;
            else TempData["Error"] = result.Message;

            return RedirectToAction(nameof(Candidates), new { id = jobId });
        }

        private void PopulateDropdowns()
        {
            ViewBag.Categories = _unitOfWork.Categories.GetAll().ToList();
            ViewBag.Locations = _unitOfWork.Locations.GetAll().ToList();
            ViewBag.Levels = _unitOfWork.Levels.GetAll().ToList();
        }

        private (int userId, int companyId, string currentRole) GetUserCompanyContext()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return (0, 0, string.Empty);

            int companyId = 0;
            var companyIdClaim = User.FindFirst("CompanyId")?.Value;
            if (!int.TryParse(companyIdClaim, out companyId) || companyId == 0)
            {
                var membership = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.UserId == userId);
                if (membership != null) companyId = membership.CompanyId;
            }

            var currentRole = User.FindFirst("CompanyRole")?.Value;
            if (string.IsNullOrEmpty(currentRole) && companyId > 0)
            {
                var membership = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.CompanyId == companyId && m.UserId == userId);
                currentRole = membership?.CompanyRole;
            }

            return (userId, companyId, currentRole ?? "HR_STAFF");
        }
    }
}

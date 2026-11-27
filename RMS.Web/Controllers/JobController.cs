using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RMS.BLL.DTOs;
using RMS.BLL.Services;
using RMS.Core.Interfaces;

namespace RMS.Web.Controllers
{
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
        public async Task<IActionResult> Index(string q = "", int? categoryId = null, int? locationId = null, int? levelId = null, string jobType = null, int page = 1)
        {
            var filter = new JobFilterDto
            {
                Keyword = q,
                CategoryId = categoryId,
                LocationId = locationId,
                LevelId = levelId,
                JobType = jobType,
                Page = page,
                PageSize = 12
            };

            var jobs = await _jobService.SearchPublicJobsAsync(filter);

            ViewBag.Categories = _unitOfWork.Categories.GetAll().ToList();
            ViewBag.Locations = _unitOfWork.Locations.GetAll().ToList();
            ViewBag.Levels = _unitOfWork.Levels.GetAll().ToList();

            ViewBag.Keyword = q;
            ViewBag.SelectedCategory = categoryId;
            ViewBag.SelectedLocation = locationId;
            ViewBag.SelectedLevel = levelId;
            ViewBag.SelectedJobType = jobType;

            return View(jobs);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            if (id <= 0) return RedirectToAction(nameof(Index));

            int? candidateUserId = GetCurrentUserId();
            var job = await _jobService.GetPublicJobDetailAsync(id, candidateUserId);
            if (job == null) return NotFound();

            if (candidateUserId.HasValue)
            {
                var candidate = _unitOfWork.Candidates.GetAll()
                    .FirstOrDefault(c => c.UserId == candidateUserId.Value && !c.IsDeleted);
                if (candidate != null)
                {
                    ViewBag.CandidateCvs = _unitOfWork.CandidateCvs.GetAll()
                        .Where(cv => cv.CandidateId == candidate.Id && !cv.IsDeleted)
                        .OrderByDescending(cv => cv.IsDefault)
                        .ToList();
                }
            }

            return View(job);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(ApplyJobDto dto)
        {
            var candidateUserId = GetCurrentUserId();
            if (!candidateUserId.HasValue)
            {
                return Redirect($"/Auth/Login?returnUrl=/Job/Detail/{dto.JobId}");
            }

            var result = await _applicationService.ApplyJobAsync(dto, candidateUserId.Value);
            if (result.Success)
            {
                TempData["Success"] = result.Message;
            }
            else
            {
                TempData["Error"] = result.Message;
            }

            return RedirectToAction(nameof(Detail), new { id = dto.JobId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleSave(int id)
        {
            var candidateUserId = GetCurrentUserId();
            if (!candidateUserId.HasValue)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập tài khoản Ứng viên để lưu tin." });
            }

            var result = await _applicationService.ToggleSaveJobAsync(id, candidateUserId.Value);
            return Json(new { success = result.Success, message = result.Message, isSaved = result.Data });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Report(int jobId, string reason, string description, string reporterEmail, string reporterName)
        {
            var job = _unitOfWork.Jobs.GetById(jobId);
            if (job == null || job.IsDeleted)
            {
                if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                {
                    return Json(new { success = false, message = "Bài đăng tuyển dụng không tồn tại hoặc đã bị xóa." });
                }
                TempData["Error"] = "Bài đăng tuyển dụng không tồn tại hoặc đã bị xóa.";
                return RedirectToAction(nameof(Index));
            }

            var userId = GetCurrentUserId();
            var user = userId.HasValue ? _unitOfWork.Users.GetById(userId.Value) : null;

            var email = !string.IsNullOrWhiteSpace(reporterEmail)
                ? reporterEmail.Trim()
                : (user?.Email ?? "anonymous@rms.local");

            var name = !string.IsNullOrWhiteSpace(reporterName)
                ? reporterName.Trim()
                : (User.Identity.IsAuthenticated ? User.Identity.Name : "Ẩn danh");

            var report = new RMS.Core.Entities.JobReport
            {
                JobId = jobId,
                ReporterUserId = userId,
                ReporterEmail = email,
                ReporterName = name,
                Reason = string.IsNullOrWhiteSpace(reason) ? "OTHER" : reason.Trim().ToUpper(),
                Description = string.IsNullOrWhiteSpace(description) ? "Người dùng báo cáo vi phạm" : description.Trim(),
                Status = "PENDING",
                CreatedAt = DateTime.Now
            };

            _unitOfWork.JobReports.Add(report);
            _unitOfWork.Complete();

            var message = "Cảm ơn bạn đã gửi phản ánh! Ban Quản trị RMS sẽ xem xét và xử lý trong thời gian sớm nhất.";

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true, message = message });
            }

            TempData["Success"] = message;
            return RedirectToAction(nameof(Detail), new { id = jobId });
        }

        private int? GetCurrentUserId()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdStr, out int userId)) return userId;
            return null;
        }
    }
}

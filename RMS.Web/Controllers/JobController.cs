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

        private int? GetCurrentUserId()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(userIdStr, out int userId)) return userId;
            return null;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RMS.BLL.DTOs;
using RMS.BLL.Services;
using RMS.Core.Entities;
using RMS.Core.Interfaces;
using RMS.Web.Models;
using RMS.Web.ViewComponents;
using RMS.Web.ViewModels;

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
        public async Task<IActionResult> Index(string q = "", int? categoryId = null, int? subCategoryId = null, int? locationId = null, int? levelId = null, string jobType = null, int page = 1)
        {
            var filter = new JobFilterDto
            {
                Keyword = q,
                CategoryId = categoryId,
                SubCategoryId = subCategoryId,
                LocationId = locationId,
                LevelId = levelId,
                JobType = jobType,
                Page = page,
                PageSize = 12
            };

            var jobs = await _jobService.SearchPublicJobsAsync(filter);

            var allCategories = _unitOfWork.Categories.GetAll().ToList();
            var subQuery = _unitOfWork.SubCategories.GetAll().AsEnumerable();
            if (categoryId.HasValue)
            {
                subQuery = subQuery.Where(s => s.CategoryId == categoryId.Value);
            }

            ViewBag.Categories = allCategories;
            ViewBag.SubCategories = subQuery.OrderBy(s => s.CategoryId).ThenBy(s => s.Name).ToList();
            ViewBag.Locations = _unitOfWork.Locations.GetAll().ToList();
            ViewBag.Levels = _unitOfWork.Levels.GetAll().ToList();

            ViewBag.Keyword = q;
            ViewBag.SelectedCategory = categoryId;
            ViewBag.SelectedSubCategory = subCategoryId;
            ViewBag.SelectedLocation = locationId;
            ViewBag.SelectedLevel = levelId;
            ViewBag.SelectedJobType = jobType;
            ViewBag.Pagination = new PaginationViewModel
            {
                CurrentPage = page < 1 ? 1 : page,
                PageSize = filter.PageSize,
                TotalItems = filter.TotalCount,
                TotalPages = Math.Max(1, (int)Math.Ceiling(filter.TotalCount / (double)filter.PageSize)),
                AccentColor = "emerald"
            };

            return View(jobs);
        }

        [HttpGet]
        public async Task<IActionResult> Detail(int id)
        {
            if (id <= 0) return RedirectToAction(nameof(Index));

            int? candidateUserId = GetCurrentUserId();
            var job = await _jobService.GetPublicJobDetailAsync(id, candidateUserId);
            if (job == null) return NotFound();

            var candidateCvs = new List<CandidateCv>();
            var savedJobIds = new HashSet<int>();

            if (candidateUserId.HasValue)
            {
                var candidate = _unitOfWork.Candidates.GetAll()
                    .FirstOrDefault(c => c.UserId == candidateUserId.Value && !c.IsDeleted);
                if (candidate != null)
                {
                    candidateCvs = _unitOfWork.CandidateCvs.GetAll()
                        .Where(cv => cv.CandidateId == candidate.Id && !cv.IsDeleted)
                        .OrderByDescending(cv => cv.IsDefault)
                        .ToList();
                    savedJobIds = _unitOfWork.SavedJobs.GetAll()
                        .Where(s => s.CandidateId == candidate.Id)
                        .Select(s => s.JobId)
                        .ToHashSet();
                }
            }

            var locations = _unitOfWork.Locations.GetAll().OrderBy(l => l.Id).ToList();
            var categories = _unitOfWork.Categories.GetAll()
                .Where(c => !string.Equals(c.Name, "Back end", StringComparison.OrdinalIgnoreCase))
                .OrderBy(c => c.Id)
                .ToList();

            var relatedJobs = BuildRelatedJobs(job, locations, savedJobIds);

            var vm = new JobDetailPageViewModel
            {
                Job = job,
                CandidateCvs = candidateCvs,
                Locations = locations,
                Categories = categories,
                RelatedJobs = relatedJobs
            };

            return View(vm);
        }

        private List<JobCardModel> BuildRelatedJobs(JobDetailDto currentJob, List<Location> locationsList, HashSet<int> savedJobIds)
        {
            var today = DateTime.Today;
            var allPublished = _unitOfWork.Jobs.GetAll()
                .Where(j => !j.IsDeleted && j.Status == "PUBLISHED" && j.Deadline >= today && j.Id != currentJob.Id)
                .ToList();

            var catJobIds = new HashSet<int>();
            if (currentJob.CategoryIds.Any())
            {
                catJobIds = _unitOfWork.JobCategories.GetAll()
                    .Where(jc => currentJob.CategoryIds.Contains(jc.CategoryId))
                    .Select(jc => jc.JobId)
                    .ToHashSet();
            }

            var ordered = allPublished
                .OrderByDescending(j => j.CompanyId == currentJob.CompanyId ? 2 : (catJobIds.Contains(j.Id) ? 1 : 0))
                .ThenByDescending(j => j.CreatedAt)
                .Take(6)
                .ToList();

            var compIds = ordered.Select(j => j.CompanyId).Distinct().ToList();
            var companies = _unitOfWork.Companies.GetAll()
                .Where(c => compIds.Contains(c.Id))
                .ToDictionary(c => c.Id);
            var levels = _unitOfWork.Levels.GetAll().ToDictionary(l => l.Id, l => l.Name);
            var locationsById = locationsList.ToDictionary(l => l.Id, l => l.Name);
            var jobLocs = _unitOfWork.JobLocations.GetAll()
                .Where(jl => ordered.Select(o => o.Id).Contains(jl.JobId))
                .GroupBy(jl => jl.JobId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.LocationId).ToList());

            return ordered.Select(j =>
            {
                companies.TryGetValue(j.CompanyId, out var comp);
                var locName = "Toàn quốc";
                if (jobLocs.TryGetValue(j.Id, out var lIds) && lIds.Any() && locationsById.TryGetValue(lIds[0], out var ln))
                {
                    locName = ln;
                }
                else if (!string.IsNullOrWhiteSpace(j.WorkProvince))
                {
                    locName = j.WorkProvince;
                }

                string salaryText = "Thỏa thuận";
                if (!j.IsSalaryAgreement && (j.SalaryMin.HasValue || j.SalaryMax.HasValue))
                {
                    string Fmt(decimal v) => v >= 1000000m ? ((v / 1000000m) % 1 == 0 ? $"{v / 1000000m:0}" : $"{v / 1000000m:0.#}") : $"{v:N0}";
                    salaryText = j.SalaryMin.HasValue && j.SalaryMax.HasValue
                        ? $"{Fmt(j.SalaryMin.Value)} - {Fmt(j.SalaryMax.Value)} triệu"
                        : (j.SalaryMax.HasValue ? $"Tới {Fmt(j.SalaryMax.Value)} triệu" : $"Từ {Fmt(j.SalaryMin.Value)} triệu");
                }

                return new JobCardModel
                {
                    Id = j.Id,
                    CompanyId = j.CompanyId,
                    Title = j.Title,
                    CompanyName = comp?.CompanyName ?? "Doanh nghiệp",
                    CompanyLogoUrl = comp?.LogoUrl,
                    LocationName = locName,
                    SalaryText = salaryText,
                    SalaryMax = j.SalaryMax,
                    JobType = j.JobType,
                    LevelName = j.LevelId.HasValue && levels.ContainsKey(j.LevelId.Value) ? levels[j.LevelId.Value] : null,
                    Deadline = j.Deadline,
                    IsSaved = savedJobIds.Contains(j.Id),
                    IsHot = !j.IsSalaryAgreement && j.SalaryMax.HasValue && j.SalaryMax.Value >= 40000000m,
                    Variant = "compact"
                };
            }).ToList();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(ApplyJobDto dto)
        {
            if (User.IsInRole("ADMIN") || User.IsInRole("Admin"))
            {
                TempData["Error"] = "Bạn đang đăng nhập với tài khoản Quản trị viên (Admin). Admin không thể thực hiện ứng tuyển việc làm.";
                return RedirectToAction(nameof(Detail), new { id = dto.JobId });
            }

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
            if (User.IsInRole("ADMIN") || User.IsInRole("Admin"))
            {
                return Json(new { success = false, message = "Bạn đang đăng nhập với tài khoản Quản trị viên (Admin). Admin không thể thực hiện lưu tin tuyển dụng." });
            }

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

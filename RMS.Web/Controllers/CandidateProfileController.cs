using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.BLL.DTOs;
using RMS.BLL.Services;
using RMS.Core.Interfaces;
using RMS.Web.ViewModels;

namespace RMS.Web.Controllers
{
    /// <summary>
    /// Controller quản lý hồ sơ cá nhân ứng viên.
    /// Xử lý UC-C08 (Public Profile) và UC-C09 (Career Expectation).
    /// </summary>
    [Authorize]
    public class CandidateProfileController : Controller
    {
        private readonly ICandidateService _candidateService;
        private readonly ICareerExpectationService _careerExpectationService;
        private readonly IUnitOfWork _unitOfWork;

        public CandidateProfileController(
            ICandidateService candidateService,
            ICareerExpectationService careerExpectationService,
            IUnitOfWork unitOfWork)
        {
            _candidateService = candidateService;
            _careerExpectationService = careerExpectationService;
            _unitOfWork = unitOfWork;
        }

        /// <summary>GET /CandidateProfile - Trang hồ sơ cá nhân</summary>
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Auth");

            var profile = await _candidateService.GetCandidateByUserIdAsync(userId);
            if (profile == null) return NotFound();

            var viewModel = new CandidateProfileViewModel
            {
                CandidateId = profile.Id,
                FullName = profile.FullName,
                Email = profile.Email,
                Phone = profile.Phone,
                AvatarUrl = profile.AvatarUrl,
                Headline = profile.Headline,
                JobSearchStatus = profile.JobSearchStatus,
                IsPublicProfile = profile.IsPublicProfile,
                CareerExpectation = profile.CareerExpectation
            };

            return View(viewModel);
        }

        /// <summary>GET /CandidateProfile/Edit - Form chỉnh sửa hồ sơ</summary>
        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Auth");

            var profile = await _candidateService.GetCandidateByUserIdAsync(userId);
            if (profile == null) return NotFound();

            var viewModel = new EditCandidateProfileViewModel
            {
                FullName = profile.FullName,
                Phone = profile.Phone,
                Headline = profile.Headline,
                AvatarUrl = profile.AvatarUrl,
                IsPublicProfile = profile.IsPublicProfile,
                JobSearchStatus = profile.JobSearchStatus,
                Locations = GetLocationSelectItems(),
                Categories = GetCategorySelectItems()
            };

            // Điền dữ liệu career expectation nếu có
            if (profile.CareerExpectation != null)
            {
                viewModel.DesiredSalaryMin = profile.CareerExpectation.DesiredSalaryMin;
                viewModel.DesiredSalaryMax = profile.CareerExpectation.DesiredSalaryMax;
                viewModel.DesiredJobType = profile.CareerExpectation.DesiredJobType;
                viewModel.DesiredLocationId = profile.CareerExpectation.DesiredLocationId;
                viewModel.DesiredCategoryId = profile.CareerExpectation.DesiredCategoryId;
                viewModel.CareerSummary = profile.CareerExpectation.Summary;
            }

            return View(viewModel);
        }

        /// <summary>POST /CandidateProfile/Edit - Lưu chỉnh sửa hồ sơ</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditCandidateProfileViewModel model)
        {
            var userId = GetCurrentUserId();
            if (userId == 0) return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
            {
                model.Locations = GetLocationSelectItems();
                model.Categories = GetCategorySelectItems();
                return View(model);
            }

            // Cập nhật thông tin cơ bản
            var updateDto = new UpdateCandidateDto
            {
                FullName = model.FullName,
                Phone = model.Phone,
                Headline = model.Headline,
                AvatarUrl = model.AvatarUrl,
                IsPublicProfile = model.IsPublicProfile,
                JobSearchStatus = model.JobSearchStatus
            };

            var updateResult = await _candidateService.UpdateCandidateProfileAsync(userId, updateDto);
            if (!updateResult.Success)
            {
                ModelState.AddModelError("", updateResult.Message);
                model.Locations = GetLocationSelectItems();
                model.Categories = GetCategorySelectItems();
                return View(model);
            }

            // Cập nhật kỳ vọng nghề nghiệp (Upsert)
            var profile = await _candidateService.GetCandidateByUserIdAsync(userId);
            if (profile != null)
            {
                var expectationDto = new UpsertCareerExpectationDto
                {
                    DesiredSalaryMin = model.DesiredSalaryMin,
                    DesiredSalaryMax = model.DesiredSalaryMax,
                    DesiredJobType = model.DesiredJobType,
                    DesiredLocationId = model.DesiredLocationId,
                    DesiredCategoryId = model.DesiredCategoryId,
                    Summary = model.CareerSummary
                };

                await _careerExpectationService.UpsertExpectationAsync(profile.Id, expectationDto);
            }

            TempData["SuccessMessage"] = "Cập nhật hồ sơ thành công!";
            return RedirectToAction("Index");
        }

        /// <summary>
        /// POST /CandidateProfile/UpdateJobSearchStatus - AJAX toggle trạng thái tìm việc
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> UpdateJobSearchStatus(bool status)
        {
            var userId = GetCurrentUserId();
            if (userId == 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập." });
            }

            var profile = await _candidateService.GetCandidateByUserIdAsync(userId);
            if (profile == null)
            {
                return Json(new { success = false, message = "Không tìm thấy hồ sơ." });
            }

            var result = await _candidateService.UpdateJobSearchStatusAsync(profile.Id, status);
            return Json(new { success = result.Success, message = result.Message, data = result.Data });
        }

        // Helpers
        private int GetCurrentUserId()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdStr, out int userId) ? userId : 0;
        }

        private List<LocationSelectItem> GetLocationSelectItems()
        {
            return _unitOfWork.Locations.GetAll()
                .Select(l => new LocationSelectItem { Id = l.Id, Name = l.Name })
                .OrderBy(l => l.Name)
                .ToList();
        }

        private List<CategorySelectItem> GetCategorySelectItems()
        {
            return _unitOfWork.Categories.GetAll()
                .Select(c => new CategorySelectItem { Id = c.Id, Name = c.Name })
                .OrderBy(c => c.Name)
                .ToList();
        }
    }
}

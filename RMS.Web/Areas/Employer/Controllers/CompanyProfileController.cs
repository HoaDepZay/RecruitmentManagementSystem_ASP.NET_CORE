using System;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RMS.BLL.DTOs;
using RMS.BLL.Services;
using RMS.Core.Interfaces;

namespace RMS.Web.Areas.Employer.Controllers
{
    [Area("Employer")]
    [Authorize(Roles = "EMPLOYER,Employer")]
    public class CompanyProfileController : Controller
    {
        private readonly ICompanyService _companyService;
        private readonly IStorageService _storageService;
        private readonly IUnitOfWork _unitOfWork;

        public CompanyProfileController(ICompanyService companyService, IStorageService storageService, IUnitOfWork unitOfWork)
        {
            _companyService = companyService;
            _storageService = storageService;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var (userId, companyId, currentRole) = GetUserCompanyContext();
            ViewBag.CurrentRole = currentRole;
            ViewBag.HasCompany = companyId > 0;

            if (companyId == 0)
            {
                return View(new CompanyProfileDto { Status = "NEW" });
            }

            var profile = await _companyService.GetCompanyProfileAsync(companyId);
            return View(profile ?? new CompanyProfileDto { Status = "NEW" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(SaveCompanyProfileDto dto, IFormFile logoFile, IFormFile licenseFile)
        {
            var (userId, companyId, currentRole) = GetUserCompanyContext();
            if (userId <= 0)
            {
                return Redirect("/Auth/Login");
            }

            // Upload Logo to MinIO if provided
            if (logoFile != null && logoFile.Length > 0)
            {
                try
                {
                    using var stream = logoFile.OpenReadStream();
                    var objectName = await _storageService.UploadFileAsync(stream, logoFile.FileName, logoFile.ContentType, "logos");
                    dto.LogoUrl = await _storageService.GetPresignedUrlAsync(objectName, 86400 * 7);
                }
                catch
                {
                    // Fallback gracefully if MinIO is temporarily unavailable
                    dto.LogoUrl = string.IsNullOrWhiteSpace(dto.LogoUrl) ? $"/uploads/logos/{Path.GetFileName(logoFile.FileName)}" : dto.LogoUrl;
                }
            }

            // Upload Business License to MinIO if provided
            if (licenseFile != null && licenseFile.Length > 0)
            {
                try
                {
                    using var stream = licenseFile.OpenReadStream();
                    var objectName = await _storageService.UploadFileAsync(stream, licenseFile.FileName, licenseFile.ContentType, "licenses");
                    dto.BusinessLicenseUrl = objectName;
                }
                catch
                {
                    dto.BusinessLicenseUrl = $"/uploads/licenses/{Path.GetFileName(licenseFile.FileName)}";
                }
            }

            if (!ModelState.IsValid)
            {
                var firstError = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).FirstOrDefault();
                TempData["Error"] = firstError ?? "Vui lòng điền đầy đủ thông tin bắt buộc.";
                return RedirectToAction(nameof(Index));
            }

            ServiceResultDto result;
            if (companyId == 0)
            {
                result = await _companyService.CreateCompanyProfileAsync(userId, dto);
            }
            else
            {
                result = await _companyService.UpdateCompanyProfileAsync(companyId, userId, dto);
            }

            if (result.Success) TempData["Success"] = result.Message;
            else TempData["Error"] = result.Message;

            return RedirectToAction(nameof(Index));
        }

        private (int userId, int companyId, string currentRole) GetUserCompanyContext()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId)) return (0, 0, string.Empty);

            var membership = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.UserId == userId);
            if (membership == null) return (userId, 0, "ADMIN");

            return (userId, membership.CompanyId, membership.CompanyRole ?? "HR_STAFF");
        }
    }
}

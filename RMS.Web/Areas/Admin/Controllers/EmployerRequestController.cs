using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.BLL.Services;
using RMS.Core.Entities;
using RMS.Core.Interfaces;

namespace RMS.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "ADMIN,Admin")]
    public class EmployerRequestController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;

        public EmployerRequestController(IUnitOfWork unitOfWork, IEmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Index(string status = "PENDING")
        {
            var query = _unitOfWork.Companies.GetAll().Where(c => !c.IsDeleted);

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(c => c.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
            }

            var companies = query.OrderByDescending(c => c.CreatedAt).ToList();

            // Count pending
            ViewBag.PendingCount = _unitOfWork.Companies.GetAll().Count(c => c.Status == "PENDING" && !c.IsDeleted);
            ViewBag.ApprovedCount = _unitOfWork.Companies.GetAll().Count(c => c.Status == "APPROVED" && !c.IsDeleted);
            ViewBag.RejectedCount = _unitOfWork.Companies.GetAll().Count(c => c.Status == "REJECTED" && !c.IsDeleted);
            ViewBag.CurrentStatus = status;

            return View(companies);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var company = _unitOfWork.Companies.GetById(id);
            if (company == null || company.IsDeleted)
            {
                TempData["Error"] = "Công ty không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            company.Status = "APPROVED";
            company.UpdatedAt = DateTime.Now;
            _unitOfWork.Companies.Update(company);
            _unitOfWork.Complete();

            // Notify owner if found
            var ownerMember = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(cm => cm.CompanyId == id && cm.CompanyRole == "ADMIN");
            if (ownerMember != null)
            {
                var ownerUser = _unitOfWork.Users.GetById(ownerMember.UserId);
                if (ownerUser != null && !string.IsNullOrEmpty(ownerUser.Email))
                {
                    try
                    {
                        await _emailService.SendEmailAsync(
                            ownerUser.Email,
                            "[NexusTalent] Hồ sơ doanh nghiệp đã được phê duyệt!",
                            $"Xin chúc mừng! Hồ sơ công ty {company.CompanyName} của bạn đã được Admin kiểm duyệt và kích hoạt thành công trên hệ thống NexusTalent. Bạn có thể đăng tin tuyển dụng ngay bây giờ."
                        );
                    }
                    catch { }
                }
            }

            TempData["Success"] = $"Đã phê duyệt công ty {company.CompanyName} thành công!";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id, string reason = null)
        {
            var company = _unitOfWork.Companies.GetById(id);
            if (company == null || company.IsDeleted)
            {
                TempData["Error"] = "Công ty không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            company.Status = "REJECTED";
            company.UpdatedAt = DateTime.Now;
            _unitOfWork.Companies.Update(company);
            _unitOfWork.Complete();

            // Notify owner
            var ownerMember = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(cm => cm.CompanyId == id && cm.CompanyRole == "ADMIN");
            if (ownerMember != null)
            {
                var ownerUser = _unitOfWork.Users.GetById(ownerMember.UserId);
                if (ownerUser != null && !string.IsNullOrEmpty(ownerUser.Email))
                {
                    try
                    {
                        await _emailService.SendEmailAsync(
                            ownerUser.Email,
                            "[NexusTalent] Thông báo từ chối hồ sơ doanh nghiệp",
                            $"Chào bạn, hồ sơ doanh nghiệp {company.CompanyName} đã bị từ chối phê duyệt. Lý do: {reason ?? "Thông tin giấy phép kinh doanh hoặc MST không hợp lệ"}. Vui lòng liên hệ hỗ trợ hoặc cập nhật lại hồ sơ."
                        );
                    }
                    catch { }
                }
            }

            TempData["Success"] = $"Đã từ chối công ty {company.CompanyName}.";
            return RedirectToAction(nameof(Index));
        }
    }
}

using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RMS.BLL.Services;
using RMS.Core.Entities;
using RMS.Core.Interfaces;
using RMS.Web.Areas.Admin.Models;

namespace RMS.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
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
        public IActionResult Index(string status = "PENDING", string q = "")
        {
            var allCompanies = _unitOfWork.Companies.GetAll()
                .Where(c => !c.IsDeleted)
                .ToList();

            var allMembers = _unitOfWork.CompanyMembers.GetAll().ToList();
            var allUsers = _unitOfWork.Users.GetAll().ToList();
            var allJobs = _unitOfWork.Jobs.GetAll().Where(j => !j.IsDeleted).ToList();

            var pendingCount = allCompanies.Count(c => string.Equals(c.Status, "PENDING", StringComparison.OrdinalIgnoreCase));
            var approvedCount = allCompanies.Count(c => string.Equals(c.Status, "APPROVED", StringComparison.OrdinalIgnoreCase));
            var rejectedCount = allCompanies.Count(c => string.Equals(c.Status, "REJECTED", StringComparison.OrdinalIgnoreCase));
            var allCount = allCompanies.Count;

            var filtered = allCompanies.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                filtered = filtered.Where(c => string.Equals(c.Status, status, StringComparison.OrdinalIgnoreCase));
            }

            var items = filtered.Select(c =>
            {
                var member = allMembers.FirstOrDefault(m => m.CompanyId == c.Id && m.CompanyRole == "ADMIN") 
                             ?? allMembers.FirstOrDefault(m => m.CompanyId == c.Id);
                var user = member != null ? allUsers.FirstOrDefault(u => u.Id == member.UserId) : null;
                var jobCount = allJobs.Count(j => j.CompanyId == c.Id);

                return new EmployerRequestItemDto
                {
                    Id = c.Id,
                    CompanyName = c.CompanyName,
                    TaxCode = c.TaxCode,
                    Address = c.Address,
                    Website = c.Website,
                    Phone = c.Phone,
                    ContactName = c.ContactName,
                    LogoUrl = c.LogoUrl,
                    BusinessLicenseUrl = c.BusinessLicenseUrl,
                    Status = c.Status ?? "PENDING",
                    RejectionReason = c.RejectionReason,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    OwnerUserId = user?.Id,
                    OwnerEmail = user?.Email,
                    OwnerEmailVerified = user?.IsEmailVerified ?? false,
                    OwnerStatus = user?.Status ?? "INACTIVE",
                    TotalJobs = jobCount
                };
            }).ToList();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var query = q.Trim().ToLower();
                items = items.Where(i =>
                    (!string.IsNullOrEmpty(i.CompanyName) && i.CompanyName.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(i.TaxCode) && i.TaxCode.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(i.OwnerEmail) && i.OwnerEmail.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(i.ContactName) && i.ContactName.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(i.Phone) && i.Phone.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(i.Address) && i.Address.ToLower().Contains(query))
                ).ToList();
            }

            // Order: PENDING first, then by CreatedAt DESC
            items = items.OrderByDescending(i => i.CreatedAt).ToList();

            var viewModel = new EmployerRequestIndexViewModel
            {
                Companies = items,
                PendingCount = pendingCount,
                ApprovedCount = approvedCount,
                RejectedCount = rejectedCount,
                AllCount = allCount,
                CurrentStatus = status?.ToUpper() ?? "PENDING",
                SearchQuery = q
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var company = _unitOfWork.Companies.GetById(id);
            if (company == null || company.IsDeleted)
            {
                TempData["Error"] = "Không tìm thấy thông tin Doanh nghiệp.";
                return RedirectToAction("Index");
            }

            company.Status = "APPROVED";
            company.UpdatedAt = DateTime.Now;
            _unitOfWork.Companies.Update(company);

            // Activate associated user(s)
            var members = _unitOfWork.CompanyMembers.GetAll().Where(m => m.CompanyId == id).ToList();
            foreach (var m in members)
            {
                var user = _unitOfWork.Users.GetById(m.UserId);
                if (user != null)
                {
                    user.Status = "ACTIVE";
                    user.UpdatedAt = DateTime.Now;
                    _unitOfWork.Users.Update(user);

                    // Create Notification
                    var notif = new Notification
                    {
                        UserId = user.Id,
                        Title = "Hồ sơ Doanh nghiệp đã được phê duyệt!",
                        Content = $"Chúc mừng! Hồ sơ Doanh nghiệp '{company.CompanyName}' đã được Ban Quản trị phê duyệt thành công. Bạn có thể đăng nhập và đăng tin tuyển dụng ngay bây giờ.",
                        CreatedAt = DateTime.Now,
                        IsRead = false
                    };
                    _unitOfWork.Notifications.Add(notif);

                    // Send Email
                    try
                    {
                        var emailBody = $@"
                            <div style='font-family:Arial,sans-serif;line-height:1.6;color:#333;max-width:550px;margin:0 auto;padding:24px;border:1px solid #e2e8f0;border-radius:12px;'>
                                <div style='text-align:center;margin-bottom:20px;'>
                                    <h2 style='color:#16a34a;margin:0;'>Hồ sơ Doanh nghiệp đã được Phê duyệt!</h2>
                                </div>
                                <p>Xin chào <b>{company.ContactName ?? "Quý Doanh nghiệp"}</b>,</p>
                                <p>Ban Quản trị hệ thống Tuyển dụng RMS xin thông báo: Hồ sơ đăng ký của doanh nghiệp <b>{company.CompanyName}</b> (MST: {company.TaxCode}) đã được kiểm duyệt và <b>phê duyệt thành công</b>.</p>
                                <div style='background-color:#f0fdf4;border-left:4px solid #16a34a;padding:12px 16px;margin:20px 0;border-radius:4px;'>
                                    <p style='margin:0;color:#166534;font-weight:600;'>Tài khoản của bạn đã được kích hoạt đầy đủ quyền hạn Nhà tuyển dụng.</p>
                                </div>
                                <p>Bạn có thể tiến hành đăng nhập vào hệ thống để thiết lập thương hiệu tuyển dụng và đăng các vị trí việc làm mới.</p>
                                <div style='text-align:center;margin:25px 0;'>
                                    <a href='https://localhost:50992/Auth/Login' style='background-color:#2563eb;color:#ffffff;padding:12px 28px;text-decoration:none;border-radius:8px;font-weight:bold;display:inline-block;'>Đăng nhập ngay</a>
                                </div>
                                <p style='color:#64748b;font-size:13px;border-top:1px solid #e2e8f0;padding-top:16px;margin-top:24px;'>Trân trọng,<br>Ban Quản trị Hệ thống RMS</p>
                            </div>";
                        await _emailService.SendEmailAsync(user.Email, $"[RMS] Thông báo phê duyệt hồ sơ Doanh nghiệp - {company.CompanyName}", emailBody);
                    }
                    catch
                    {
                        // Email sending error shouldn't fail transaction
                    }
                }
            }

            _unitOfWork.Complete();
            TempData["Success"] = $"Đã phê duyệt Doanh nghiệp '{company.CompanyName}' thành công!";

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true, message = $"Đã phê duyệt Doanh nghiệp '{company.CompanyName}' thành công!" });
            }

            return RedirectToAction("Index", new { status = "APPROVED" });
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int id, string reason)
        {
            var company = _unitOfWork.Companies.GetById(id);
            if (company == null || company.IsDeleted)
            {
                TempData["Error"] = "Không tìm thấy thông tin Doanh nghiệp.";
                return RedirectToAction("Index");
            }

            var rejectionReason = string.IsNullOrWhiteSpace(reason)
                ? "Thông tin đăng ký chưa đầy đủ hoặc không hợp lệ theo quy chế hoạt động của sàn."
                : reason.Trim();

            company.Status = "REJECTED";
            company.RejectionReason = rejectionReason;
            company.UpdatedAt = DateTime.Now;
            _unitOfWork.Companies.Update(company);

            // Inactive user
            var members = _unitOfWork.CompanyMembers.GetAll().Where(m => m.CompanyId == id).ToList();
            foreach (var m in members)
            {
                var user = _unitOfWork.Users.GetById(m.UserId);
                if (user != null)
                {
                    user.Status = "INACTIVE";
                    user.UpdatedAt = DateTime.Now;
                    _unitOfWork.Users.Update(user);

                    var notif = new Notification
                    {
                        UserId = user.Id,
                        Title = "Hồ sơ Doanh nghiệp chưa được phê duyệt",
                        Content = $"Rất tiếc, hồ sơ Doanh nghiệp '{company.CompanyName}' chưa được duyệt. Lý do: {rejectionReason}.",
                        CreatedAt = DateTime.Now,
                        IsRead = false
                    };
                    _unitOfWork.Notifications.Add(notif);

                    try
                    {
                        var emailBody = $@"
                            <div style='font-family:Arial,sans-serif;line-height:1.6;color:#333;max-width:550px;margin:0 auto;padding:24px;border:1px solid #e2e8f0;border-radius:12px;'>
                                <div style='text-align:center;margin-bottom:20px;'>
                                    <h2 style='color:#dc2626;margin:0;'>Kết quả Kiểm duyệt Hồ sơ Doanh nghiệp</h2>
                                </div>
                                <p>Xin chào <b>{company.ContactName ?? "Quý Doanh nghiệp"}</b>,</p>
                                <p>Ban Quản trị hệ thống RMS đã kiểm tra hồ sơ đăng ký của doanh nghiệp <b>{company.CompanyName}</b> (MST: {company.TaxCode}).</p>
                                <div style='background-color:#fef2f2;border-left:4px solid #dc2626;padding:14px 16px;margin:20px 0;border-radius:4px;'>
                                    <p style='margin:0 0 6px 0;color:#991b1b;font-weight:bold;'>Lý do chưa được phê duyệt:</p>
                                    <p style='margin:0;color:#7f1d1d;'>{rejectionReason}</p>
                                </div>
                                <p>Quý Doanh nghiệp có thể phản hồi lại email này hoặc liên hệ bộ phận hỗ trợ khách hàng để được hướng dẫn bổ sung hồ sơ hợp lệ.</p>
                                <p style='color:#64748b;font-size:13px;border-top:1px solid #e2e8f0;padding-top:16px;margin-top:24px;'>Trân trọng,<br>Ban Quản trị Hệ thống RMS</p>
                            </div>";
                        await _emailService.SendEmailAsync(user.Email, $"[RMS] Kết quả kiểm duyệt hồ sơ Doanh nghiệp - {company.CompanyName}", emailBody);
                    }
                    catch
                    {
                    }
                }
            }

            _unitOfWork.Complete();
            TempData["Success"] = $"Đã từ chối hồ sơ doanh nghiệp '{company.CompanyName}'.";

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true, message = $"Đã từ chối hồ sơ Doanh nghiệp '{company.CompanyName}'." });
            }

            return RedirectToAction("Index", new { status = "REJECTED" });
        }

        [HttpGet]
        public IActionResult Detail(int id)
        {
            var company = _unitOfWork.Companies.GetById(id);
            if (company == null || company.IsDeleted)
            {
                return NotFound(new { success = false, message = "Không tìm thấy doanh nghiệp." });
            }

            var member = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.CompanyId == id);
            var user = member != null ? _unitOfWork.Users.GetById(member.UserId) : null;
            var jobs = _unitOfWork.Jobs.GetAll().Where(j => j.CompanyId == id && !j.IsDeleted).ToList();

            var data = new
            {
                company.Id,
                company.CompanyName,
                company.TaxCode,
                company.Address,
                company.Website,
                company.Phone,
                company.ContactName,
                company.LogoUrl,
                company.BusinessLicenseUrl,
                company.Status,
                company.RejectionReason,
                CreatedAt = company.CreatedAt.ToString("dd/MM/yyyy HH:mm"),
                UpdatedAt = company.UpdatedAt.ToString("dd/MM/yyyy HH:mm"),
                Owner = user == null ? null : new
                {
                    user.Id,
                    user.Email,
                    user.IsEmailVerified,
                    user.Status
                },
                TotalJobs = jobs.Count
            };

            return Json(new { success = true, data });
        }
    }
}

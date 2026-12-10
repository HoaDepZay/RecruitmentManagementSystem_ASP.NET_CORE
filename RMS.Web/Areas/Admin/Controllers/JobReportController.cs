using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.BLL.Services;
using RMS.Core.Entities;
using RMS.Core.Interfaces;
using RMS.Web.Areas.Admin.Models;
using RMS.Web.Helpers;

namespace RMS.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "ADMIN,Admin")]
    public class JobReportController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmailService _emailService;

        public JobReportController(IUnitOfWork unitOfWork, IEmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _emailService = emailService;
        }

        private static string GetReasonText(string reason)
        {
            return reason?.ToUpper() switch
            {
                "FRAUD" => "Lừa đảo / Đa cấp / Thu phí phi pháp",
                "FEES" => "Yêu cầu ứng viên nộp lệ phí",
                "INACCURATE" => "Sai lệch thông tin tuyển dụng / Ảo",
                "INAPPROPRIATE" => "Nội dung phản cảm, phân biệt đối xử",
                "EXPIRED" => "Việc làm đã hết hạn hoặc ngừng nhận hồ sơ",
                "OTHER" => "Lý do khác",
                _ => reason ?? "Chưa phân loại"
            };
        }

        [HttpGet]
        public IActionResult Index(string status = "PENDING", string q = "", int page = 1)
        {
            var allReports = _unitOfWork.JobReports.GetAll().ToList();
            var allJobs = _unitOfWork.Jobs.GetAll().ToList();
            var allCompanies = _unitOfWork.Companies.GetAll().ToList();

            var pendingCount = allReports.Count(r => string.Equals(r.Status, "PENDING", StringComparison.OrdinalIgnoreCase));
            var resolvedCount = allReports.Count(r => string.Equals(r.Status, "RESOLVED", StringComparison.OrdinalIgnoreCase));
            var dismissedCount = allReports.Count(r => string.Equals(r.Status, "DISMISSED", StringComparison.OrdinalIgnoreCase));
            var allCount = allReports.Count;

            var filtered = allReports.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                filtered = filtered.Where(r => string.Equals(r.Status, status, StringComparison.OrdinalIgnoreCase));
            }

            var items = filtered.Select(r =>
            {
                var job = allJobs.FirstOrDefault(j => j.Id == r.JobId);
                var comp = job != null ? allCompanies.FirstOrDefault(c => c.Id == job.CompanyId) : null;

                return new JobReportItemDto
                {
                    Id = r.Id,
                    JobId = r.JobId,
                    JobTitle = job?.Title ?? "Bài đăng đã bị xóa",
                    CompanyName = comp?.CompanyName ?? "Không rõ",
                    JobStatus = job?.Status ?? "N/A",
                    JobDeadline = job?.Deadline,
                    ReporterUserId = r.ReporterUserId,
                    ReporterEmail = r.ReporterEmail,
                    ReporterName = r.ReporterName,
                    Reason = r.Reason,
                    ReasonText = GetReasonText(r.Reason),
                    Description = r.Description,
                    Status = r.Status ?? "PENDING",
                    AdminNote = r.AdminNote,
                    CreatedAt = r.CreatedAt,
                    ResolvedAt = r.ResolvedAt
                };
            }).ToList();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var query = q.Trim().ToLower();
                items = items.Where(i =>
                    (!string.IsNullOrEmpty(i.JobTitle) && i.JobTitle.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(i.CompanyName) && i.CompanyName.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(i.ReporterEmail) && i.ReporterEmail.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(i.ReporterName) && i.ReporterName.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(i.Description) && i.Description.ToLower().Contains(query)) ||
                    (!string.IsNullOrEmpty(i.ReasonText) && i.ReasonText.ToLower().Contains(query))
                ).ToList();
            }

            // Order by CreatedAt DESC
            items = items.OrderByDescending(i => i.CreatedAt).ToList();
            var (pagedItems, pagination) = PaginationHelper.Paginate(items, page, 12, "indigo");
            ViewBag.Pagination = pagination;

            var viewModel = new JobReportIndexViewModel
            {
                Reports = pagedItems,
                PendingCount = pendingCount,
                ResolvedCount = resolvedCount,
                DismissedCount = dismissedCount,
                AllCount = allCount,
                CurrentStatus = status?.ToUpper() ?? "PENDING",
                SearchQuery = q
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BlockJob(int reportId, string adminNote)
        {
            var report = _unitOfWork.JobReports.GetById(reportId);
            if (report == null)
            {
                TempData["Error"] = "Không tìm thấy báo cáo vi phạm.";
                return RedirectToAction("Index");
            }

            var job = _unitOfWork.Jobs.GetById(report.JobId);
            if (job != null)
            {
                job.Status = "BLOCKED";
                job.UpdatedAt = DateTime.Now;
                _unitOfWork.Jobs.Update(job);

                // Send notification to Employer members
                var company = _unitOfWork.Companies.GetById(job.CompanyId);
                var members = _unitOfWork.CompanyMembers.GetAll().Where(m => m.CompanyId == job.CompanyId).ToList();
                foreach (var m in members)
                {
                    var notif = new Notification
                    {
                        UserId = m.UserId,
                        Title = "Bài đăng tuyển dụng đã bị khóa do vi phạm!",
                        Content = $"Bài đăng tuyển dụng '{job.Title}' của quý công ty đã bị khóa bởi Quản trị viên do vi phạm quy chế sàn. Ghi chú kiểm duyệt: {adminNote ?? "Nội dung vi phạm tiêu chuẩn cộng đồng."}",
                        CreatedAt = DateTime.Now,
                        IsRead = false
                    };
                    _unitOfWork.Notifications.Add(notif);
                }
            }

            report.Status = "RESOLVED";
            report.AdminNote = string.IsNullOrWhiteSpace(adminNote) ? "Đã xác minh vi phạm và khóa bài đăng tuyển dụng." : adminNote.Trim();
            report.ResolvedAt = DateTime.Now;
            _unitOfWork.JobReports.Update(report);

            // Notify reporter if user account exists
            if (report.ReporterUserId.HasValue)
            {
                var reporterNotif = new Notification
                {
                    UserId = report.ReporterUserId.Value,
                    Title = "Báo cáo vi phạm của bạn đã được xử lý",
                    Content = $"Cảm ơn bạn đã phản ánh! Bài đăng '{job?.Title ?? "vi phạm"}' đã được Ban Quản trị xác minh và gỡ bỏ khỏi sàn.",
                    CreatedAt = DateTime.Now,
                    IsRead = false
                };
                _unitOfWork.Notifications.Add(reporterNotif);
            }

            _unitOfWork.Complete();

            TempData["Success"] = "Đã khóa bài đăng tuyển dụng vi phạm và cập nhật trạng thái báo cáo thành công!";

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true, message = "Đã khóa bài đăng thành công!" });
            }

            return RedirectToAction("Index", new { status = "RESOLVED" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Dismiss(int reportId, string adminNote)
        {
            var report = _unitOfWork.JobReports.GetById(reportId);
            if (report == null)
            {
                TempData["Error"] = "Không tìm thấy báo cáo vi phạm.";
                return RedirectToAction("Index");
            }

            report.Status = "DISMISSED";
            report.AdminNote = string.IsNullOrWhiteSpace(adminNote) ? "Báo cáo chưa đủ căn cứ xác định vi phạm." : adminNote.Trim();
            report.ResolvedAt = DateTime.Now;
            _unitOfWork.JobReports.Update(report);
            _unitOfWork.Complete();

            TempData["Success"] = "Đã bác bỏ báo cáo vi phạm.";

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return Json(new { success = true, message = "Đã bác bỏ báo cáo vi phạm." });
            }

            return RedirectToAction("Index", new { status = "DISMISSED" });
        }

        [HttpGet]
        public IActionResult Detail(int id)
        {
            var report = _unitOfWork.JobReports.GetById(id);
            if (report == null)
            {
                return NotFound(new { success = false, message = "Không tìm thấy báo cáo." });
            }

            var job = _unitOfWork.Jobs.GetById(report.JobId);
            var company = job != null ? _unitOfWork.Companies.GetById(job.CompanyId) : null;

            var data = new
            {
                report.Id,
                report.JobId,
                JobTitle = job?.Title ?? "Không rõ",
                JobStatus = job?.Status ?? "N/A",
                JobDeadline = job?.Deadline.ToString("dd/MM/yyyy"),
                CompanyName = company?.CompanyName ?? "Không rõ",
                CompanyTaxCode = company?.TaxCode,
                CompanyAddress = company?.Address,
                report.ReporterEmail,
                report.ReporterName,
                Reason = report.Reason,
                ReasonText = GetReasonText(report.Reason),
                report.Description,
                report.Status,
                report.AdminNote,
                CreatedAt = report.CreatedAt.ToString("dd/MM/yyyy HH:mm"),
                ResolvedAt = report.ResolvedAt?.ToString("dd/MM/yyyy HH:mm")
            };

            return Json(new { success = true, data });
        }
    }
}

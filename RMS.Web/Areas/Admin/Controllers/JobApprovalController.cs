using System;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.Core.Entities;
using RMS.Core.Interfaces;

namespace RMS.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "ADMIN,Admin")]
    public class JobApprovalController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public JobApprovalController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Index(string status = null, string search = null)
        {
            var jobs = _unitOfWork.Jobs.GetAll().Where(j => !j.IsDeleted).ToList();

            if (!string.IsNullOrEmpty(status))
            {
                jobs = jobs.Where(j => j.Status.Equals(status, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            var companies = _unitOfWork.Companies.GetAll().ToDictionary(c => c.Id, c => c);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                jobs = jobs.Where(j => 
                    (j.Title != null && j.Title.ToLower().Contains(term)) ||
                    (companies.ContainsKey(j.CompanyId) && companies[j.CompanyId].CompanyName.ToLower().Contains(term))
                ).ToList();
            }

            jobs = jobs.OrderByDescending(j => j.CreatedAt).ToList();

            ViewBag.Companies = companies;
            ViewBag.CurrentStatus = status;
            ViewBag.Search = search;
            ViewBag.TotalCount = jobs.Count;

            return View(jobs);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CloseJob(int id)
        {
            var job = _unitOfWork.Jobs.GetById(id);
            if (job == null || job.IsDeleted)
            {
                TempData["Error"] = "Tin tuyển dụng không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            job.Status = "CLOSED";
            job.UpdatedAt = DateTime.Now;
            _unitOfWork.Jobs.Update(job);
            _unitOfWork.Complete();

            TempData["Success"] = $"Đã đóng tin tuyển dụng: {job.Title}";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult BlockJob(int id)
        {
            var job = _unitOfWork.Jobs.GetById(id);
            if (job == null || job.IsDeleted)
            {
                TempData["Error"] = "Tin tuyển dụng không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            job.Status = "BLOCKED";
            job.UpdatedAt = DateTime.Now;
            _unitOfWork.Jobs.Update(job);
            _unitOfWork.Complete();

            TempData["Success"] = $"Đã khóa vi phạm tin tuyển dụng: {job.Title}";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ReopenJob(int id)
        {
            var job = _unitOfWork.Jobs.GetById(id);
            if (job == null || job.IsDeleted)
            {
                TempData["Error"] = "Tin tuyển dụng không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            job.Status = "PUBLISHED";
            if (job.Deadline < DateTime.Today)
            {
                job.Deadline = DateTime.Today.AddDays(15);
            }
            job.UpdatedAt = DateTime.Now;
            _unitOfWork.Jobs.Update(job);
            _unitOfWork.Complete();

            TempData["Success"] = $"Đã mở lại tin tuyển dụng: {job.Title}";
            return RedirectToAction(nameof(Index));
        }
    }
}

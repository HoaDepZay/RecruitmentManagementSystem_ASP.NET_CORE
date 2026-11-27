using System;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.Core.Interfaces;

namespace RMS.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "ADMIN,Admin")]
    public class DashboardController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            var totalCandidates = _unitOfWork.Candidates.GetAll().Count(c => !c.IsDeleted);
            var totalCompanies = _unitOfWork.Companies.GetAll().Count(c => !c.IsDeleted);
            var activeJobs = _unitOfWork.Jobs.GetAll().Count(j => j.Status == "PUBLISHED" && !j.IsDeleted && j.Deadline >= DateTime.Today);
            var pendingCompanies = _unitOfWork.Companies.GetAll().Count(c => c.Status == "PENDING" && !c.IsDeleted);
            var totalApplications = _unitOfWork.Applications.GetAll().Count(a => !a.IsDeleted);
            var totalUsers = _unitOfWork.Users.GetAll().Count(u => !u.IsDeleted);

            var recentCompanies = _unitOfWork.Companies.GetAll()
                .Where(c => !c.IsDeleted)
                .OrderByDescending(c => c.CreatedAt)
                .Take(5)
                .ToList();

            var recentJobs = _unitOfWork.Jobs.GetAll()
                .Where(j => !j.IsDeleted)
                .OrderByDescending(j => j.CreatedAt)
                .Take(5)
                .ToList();

            var companiesDict = _unitOfWork.Companies.GetAll()
                .ToDictionary(c => c.Id, c => c.CompanyName);

            ViewBag.TotalCandidates = totalCandidates;
            ViewBag.TotalCompanies = totalCompanies;
            ViewBag.ActiveJobs = activeJobs;
            ViewBag.PendingCompanies = pendingCompanies;
            ViewBag.TotalApplications = totalApplications;
            ViewBag.TotalUsers = totalUsers;
            ViewBag.RecentCompanies = recentCompanies;
            ViewBag.RecentJobs = recentJobs;
            ViewBag.CompaniesDict = companiesDict;

            return View();
        }
    }
}

using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.BLL.DTOs;
using RMS.BLL.Services;
using RMS.Core.Interfaces;

namespace RMS.Web.Areas.Employer.Controllers
{
    [Area("Employer")]
    [Authorize(Roles = "EMPLOYER,Employer")]
    public class DashboardController : Controller
    {
        private readonly ICompanyService _companyService;
        private readonly IUnitOfWork _unitOfWork;

        public DashboardController(ICompanyService companyService, IUnitOfWork unitOfWork)
        {
            _companyService = companyService;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId))
            {
                return Redirect("/Auth/Login");
            }

            var membership = _unitOfWork.CompanyMembers.GetAll().FirstOrDefault(m => m.UserId == userId);
            if (membership == null)
            {
                TempData["Error"] = "Bạn chưa khai báo hồ sơ doanh nghiệp. Vui lòng hoàn tất hồ sơ công ty trước.";
                return RedirectToAction("Index", "CompanyProfile");
            }

            var dashboard = await _companyService.GetEmployerDashboardAsync(membership.CompanyId);
            ViewBag.CurrentRole = membership.CompanyRole ?? "HR_STAFF";
            return View(dashboard);
        }
    }
}

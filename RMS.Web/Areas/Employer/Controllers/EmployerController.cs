using Microsoft.AspNetCore.Mvc;
using RMS.BLL.Services;

namespace RMS.Web.Areas.Employer.Controllers
{
    [Area("Employer")]
    public class EmployerController : Controller
    {
        private readonly ICompanyService _companyService;
        private readonly IApplicationService _applicationService;

        public EmployerController(ICompanyService companyService, IApplicationService applicationService)
        {
            _companyService = companyService;
            _applicationService = applicationService;
        }

        [HttpGet]
        public ActionResult CreateJob()
        {
            // BR-E01: Ki?m tra xem công ty dã du?c duy?t chua tru?c khi cho phép vào form dang tin
            string companyId = "mock-company-id"; // L?y t? User context th?c t?
            
            if (!_companyService.CanPostJob(companyId, out string errorMsg))
            {
                TempData["Error"] = errorMsg;
                return RedirectToAction("Dashboard");
            }

            return View();
        }

        [HttpPost]
        public ActionResult ChangeApplicationStatus(string applicationId, string status)
        {
            // Ví d?: Ð?i t? PENDING sang VIEWED ho?c INTERVIEW
            if (_applicationService.UpdateStatus(applicationId, status))
            {
                // TODO: G?i Email và Push SignalR cho Candidate
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }
    }
}


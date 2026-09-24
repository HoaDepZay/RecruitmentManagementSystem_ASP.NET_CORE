using Microsoft.AspNetCore.Mvc;
using RMS.BLL.DTOs;
using RMS.BLL.Services;

namespace RMS.Web.Controllers
{
    public class CandidateController : Controller
    {
        private readonly IApplicationService _applicationService;

        // Dummy constructor for now to avoid DI crash if Ninject not fully setup
        

        // Dependency Injection via Ninject
        public CandidateController(IApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ApplyJob(ApplicationDTO dto)
        {
            if (_applicationService != null && _applicationService.ApplyForJob(dto, out string errorMsg))
            {
                return Json(new { success = true, message = "?ng tuy?n thành công!" });
            }
            
            return Json(new { success = false, message = "Có l?i x?y ra ho?c chua config DI." });
        }
    }
}

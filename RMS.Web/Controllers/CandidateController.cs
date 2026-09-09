using System.Web.Mvc;
using RMS.BLL.DTOs;
using RMS.BLL.Services;

namespace RMS.Web.Controllers
{
    public class CandidateController : Controller
    {
        private readonly IApplicationService _applicationService;

        // Dependency Injection via Ninject
        public CandidateController(IApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ApplyJob(ApplicationDTO dto)
        {
            // N?p CV thông qua BLL, BLL s? t? d?ng check Rule BR-C01 và BR-C02
            if (_applicationService.ApplyForJob(dto, out string errorMsg))
            {
                // TODO: G?i SignalR Hub d? push thông báo cho NTD
                return Json(new { success = true, message = "?ng tuy?n thành công!" });
            }
            
            return Json(new { success = false, message = errorMsg });
        }
    }
}

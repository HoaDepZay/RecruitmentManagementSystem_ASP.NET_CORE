using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RMS.BLL.DTOs;
using RMS.BLL.Services;

namespace RMS.Web.Controllers
{
    public class CandidateController : Controller
    {
        private readonly IApplicationService _applicationService;

        public CandidateController(IApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApplyJob(ApplyJobDto dto)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId))
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập để ứng tuyển." });
            }

            var result = await _applicationService.ApplyJobAsync(dto, userId);
            return Json(new { success = result.Success, message = result.Message });
        }
    }
}
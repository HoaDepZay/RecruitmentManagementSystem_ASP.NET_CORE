using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.BLL.Services;

namespace RMS.Web.Areas.Candidate.Controllers
{
    [Area("Candidate")]
    [Authorize(Roles = "CANDIDATE,Candidate")]
    public class DashboardController : Controller
    {
        private readonly IApplicationService _applicationService;

        public DashboardController(IApplicationService applicationService)
        {
            _applicationService = applicationService;
        }

        public IActionResult Index()
        {
            return RedirectToAction(nameof(AppliedJobs));
        }

        public async Task<IActionResult> AppliedJobs()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId))
            {
                return Redirect("/Auth/Login");
            }

            var applications = await _applicationService.GetCandidateApplicationsAsync(userId);
            return View(applications);
        }
    }
}

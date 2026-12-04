using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.BLL.Services;
using RMS.Core.Interfaces;

namespace RMS.Web.Controllers
{
    [Authorize(Roles = "CANDIDATE,Candidate")]
    public class CandidateProfileController : Controller
    {
        private readonly ICandidateService _candidateService;
        private readonly IUnitOfWork _unitOfWork;

        public CandidateProfileController(ICandidateService candidateService, IUnitOfWork unitOfWork)
        {
            _candidateService = candidateService;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return Redirect("/Candidate/Profile");
        }

        [HttpGet]
        public IActionResult Edit()
        {
            return Redirect("/Candidate/Profile");
        }

        [HttpPost]
        public async Task<IActionResult> UpdateJobSearchStatus(bool status)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId) || userId == 0)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập." });
            }

            var profile = await _candidateService.GetCandidateByUserIdAsync(userId);
            if (profile == null)
            {
                return Json(new { success = false, message = "Không tìm thấy hồ sơ." });
            }

            var result = await _candidateService.UpdateJobSearchStatusAsync(profile.Id, status);
            return Json(new { success = result.Success, message = result.Message, data = result.Data });
        }
    }
}

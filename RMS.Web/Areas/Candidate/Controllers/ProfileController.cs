using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.Core.Interfaces;
using System.Security.Claims;
using System.Linq;

namespace RMS.Web.Areas.Candidate.Controllers
{
    [Area("Candidate")]
    [Authorize(Roles = "Candidate")]
    public class ProfileController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProfileController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var user = _unitOfWork.Users.GetAll().FirstOrDefault(u => u.Email == email);
            if (user == null) return NotFound();

            var profile = _unitOfWork.CandidateProfiles.GetAll().FirstOrDefault(p => p.UserId == user.UserId);
            if (profile == null) return NotFound();

            ViewBag.Industries = _unitOfWork.Industries.GetAll().ToList();
            
            return View(profile);
        }

        [HttpPost]
        public IActionResult Update(RMS.Core.Entities.CandidateProfile model)
        {
            var email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var user = _unitOfWork.Users.GetAll().FirstOrDefault(u => u.Email == email);
            
            var profile = _unitOfWork.CandidateProfiles.GetAll().FirstOrDefault(p => p.UserId == user.UserId);
            
            if (profile != null)
            {
                profile.FullName = model.FullName;
                profile.Phone = model.Phone;
                profile.ContactEmail = model.ContactEmail;
                profile.Address = model.Address;
                profile.Summary = model.Summary;
                profile.GithubUrl = model.GithubUrl;
                profile.LinkedInUrl = model.LinkedInUrl;
                profile.Skills = model.Skills;
                profile.Experience = model.Experience;
                profile.Education = model.Education;
                profile.Projects = model.Projects;
                profile.Languages = model.Languages;
                profile.Certificates = model.Certificates;
                profile.JobSearchStatus = model.JobSearchStatus;
                profile.IndustryId = model.IndustryId;

                _unitOfWork.Complete();
                TempData["SuccessMessage"] = "Đã cập nhật hồ sơ cá nhân thành công!";
            }

            return RedirectToAction("Index");
        }
    }
}

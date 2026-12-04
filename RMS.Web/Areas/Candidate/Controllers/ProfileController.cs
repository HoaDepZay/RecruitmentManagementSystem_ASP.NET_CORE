using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.Core.Interfaces;
using RMS.Web.Areas.Candidate.ViewModels;
using System.Security.Claims;
using System.Linq;

namespace RMS.Web.Areas.Candidate.Controllers
{
    [Area("Candidate")]
    [Authorize(Roles = "CANDIDATE,Candidate")]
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
            var user = _unitOfWork.Users.GetAll().FirstOrDefault(u => u.Email == email && !u.IsDeleted);
            if (user == null) return NotFound();

            var candidate = _unitOfWork.Candidates.GetAll().FirstOrDefault(p => p.UserId == user.Id && !p.IsDeleted);
            if (candidate == null)
            {
                // Auto create candidate record if not exists
                candidate = new RMS.Core.Entities.Candidate
                {
                    UserId = user.Id,
                    FullName = user.Email.Split('@')[0],
                    JobSearchStatus = true
                };
                _unitOfWork.Candidates.Add(candidate);
                _unitOfWork.Complete();
            }

            var skills = _unitOfWork.CandidateSkills.GetAll().Where(s => s.CandidateId == candidate.Id).ToList();
            var exps = _unitOfWork.CandidateExperiences.GetAll().Where(e => e.CandidateId == candidate.Id).ToList();
            var edus = _unitOfWork.CandidateEducations.GetAll().Where(e => e.CandidateId == candidate.Id).ToList();
            var cvs = _unitOfWork.CandidateCvs.GetAll().Where(c => c.CandidateId == candidate.Id && !c.IsDeleted).ToList();

            var vm = new CandidateProfileViewModel
            {
                Id = candidate.Id,
                UserId = user.Id,
                FullName = candidate.FullName,
                Phone = candidate.Phone,
                Email = user.Email,
                JobSearchStatus = candidate.JobSearchStatus,
                Skills = skills,
                Experiences = exps,
                Educations = edus,
                Cvs = cvs,
                SkillsString = string.Join(", ", skills.Select(s => s.SkillName))
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult Update(CandidateProfileViewModel model)
        {
            var email = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var user = _unitOfWork.Users.GetAll().FirstOrDefault(u => u.Email == email && !u.IsDeleted);
            if (user == null) return NotFound();

            var candidate = _unitOfWork.Candidates.GetAll().FirstOrDefault(p => p.UserId == user.Id && !p.IsDeleted);
            if (candidate != null)
            {
                candidate.FullName = model.FullName ?? candidate.FullName;
                candidate.Phone = model.Phone;
                candidate.JobSearchStatus = model.JobSearchStatus;
                candidate.UpdatedAt = System.DateTime.Now;

                _unitOfWork.Candidates.Update(candidate);

                // Update Skills if provided
                if (!string.IsNullOrWhiteSpace(model.SkillsString))
                {
                    var oldSkills = _unitOfWork.CandidateSkills.GetAll().Where(s => s.CandidateId == candidate.Id).ToList();
                    _unitOfWork.CandidateSkills.RemoveRange(oldSkills);

                    var skillNames = model.SkillsString.Split(',')
                        .Select(s => s.Trim())
                        .Where(s => !string.IsNullOrEmpty(s))
                        .Distinct();

                    foreach (var sName in skillNames)
                    {
                        _unitOfWork.CandidateSkills.Add(new RMS.Core.Entities.CandidateSkill
                        {
                            CandidateId = candidate.Id,
                            SkillName = sName
                        });
                    }
                }

                _unitOfWork.Complete();
                TempData["SuccessMessage"] = "Đã cập nhật hồ sơ cá nhân thành công!";
            }

            return RedirectToAction("Index");
        }
    }
}

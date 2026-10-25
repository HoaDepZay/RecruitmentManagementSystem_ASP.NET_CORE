using System;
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
    public class MemberController : Controller
    {
        private readonly ICompanyMemberService _memberService;
        private readonly IUnitOfWork _unitOfWork;

        public MemberController(ICompanyMemberService memberService, IUnitOfWork unitOfWork)
        {
            _memberService = memberService;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var (userId, companyId, currentRole) = GetUserCompanyContext();
            if (companyId == 0)
            {
                ViewBag.Error = "Tài khoản của bạn chưa được liên kết với bất kỳ công ty nào.";
                return View(new System.Collections.Generic.List<CompanyMemberDto>());
            }

            var company = _unitOfWork.Companies.GetById(companyId);
            var members = await _memberService.GetCompanyMembersAsync(companyId, userId);

            ViewBag.Company = company;
            ViewBag.CurrentRole = currentRole;
            ViewBag.CurrentUserId = userId;

            return View(members);
        }

        [HttpPost]
        public IActionResult Index(object dummy = null)
        {
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Invite(InviteMemberDto dto)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            if (companyId == 0)
            {
                TempData["Error"] = "Không tìm thấy thông tin công ty.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                var firstError = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault();
                TempData["Error"] = firstError ?? "Dữ liệu gửi lên không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            var result = await _memberService.InviteOrAddMemberAsync(companyId, dto, userId);
            if (result.Success)
            {
                TempData["Success"] = result.Message;
            }
            else
            {
                TempData["Error"] = result.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateRole(int memberUserId, string newRole)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            if (companyId == 0)
            {
                TempData["Error"] = "Không tìm thấy thông tin công ty.";
                return RedirectToAction(nameof(Index));
            }

            var result = await _memberService.UpdateMemberRoleAsync(companyId, memberUserId, newRole, userId);
            if (result.Success)
            {
                TempData["Success"] = result.Message;
            }
            else
            {
                TempData["Error"] = result.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int memberUserId)
        {
            var (userId, companyId, _) = GetUserCompanyContext();
            if (companyId == 0)
            {
                TempData["Error"] = "Không tìm thấy thông tin công ty.";
                return RedirectToAction(nameof(Index));
            }

            var result = await _memberService.RemoveMemberAsync(companyId, memberUserId, userId);
            if (result.Success)
            {
                TempData["Success"] = result.Message;
            }
            else
            {
                TempData["Error"] = result.Message;
            }

            return RedirectToAction(nameof(Index));
        }

        private (int userId, int companyId, string currentRole) GetUserCompanyContext()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userIdStr, out int userId))
            {
                return (0, 0, string.Empty);
            }

            int companyId = 0;
            var companyIdClaim = User.FindFirst("CompanyId")?.Value;
            if (!int.TryParse(companyIdClaim, out companyId) || companyId == 0)
            {
                var membership = _unitOfWork.CompanyMembers.GetAll()
                    .FirstOrDefault(m => m.UserId == userId);
                if (membership != null)
                {
                    companyId = membership.CompanyId;
                }
            }

            var currentRole = User.FindFirst("CompanyRole")?.Value;
            if (string.IsNullOrEmpty(currentRole) && companyId > 0)
            {
                var membership = _unitOfWork.CompanyMembers.GetAll()
                    .FirstOrDefault(m => m.CompanyId == companyId && m.UserId == userId);
                currentRole = membership?.CompanyRole;
            }

            return (userId, companyId, currentRole ?? "HR_STAFF");
        }
    }
}

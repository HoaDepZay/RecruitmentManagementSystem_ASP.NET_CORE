using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.BLL.DTOs;
using RMS.BLL.Services;
using RMS.Web.Helpers;
using RMS.Web.Security;

namespace RMS.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "ADMIN,Admin")]
    public class StaffController : Controller
    {
        private readonly IStaffService _staffService;
        private readonly IPermissionService _permissionService;

        public StaffController(IStaffService staffService, IPermissionService permissionService)
        {
            _staffService = staffService;
            _permissionService = permissionService;
        }

        private int CurrentUserId => int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : 0;

        [HttpGet]
        [RequirePermission("STAFF.VIEW")]
        public IActionResult Index(string tab = "staff", string search = null, int page = 1)
        {
            var staffList = _staffService.GetAllStaff(search);
            var (pagedStaff, pagination) = PaginationHelper.Paginate(staffList, page, 12, "indigo");
            var invitations = _staffService.GetAllInvitations();

            ViewBag.Tab = tab;
            ViewBag.Search = search;
            ViewBag.Pagination = pagination;
            ViewBag.Invitations = invitations;
            ViewBag.TotalStaff = staffList.Count;
            return View(pagedStaff);
        }

        [HttpGet]
        [RequirePermission("STAFF.INVITE")]
        public IActionResult Invite()
        {
            ViewBag.Groups = _permissionService.GetAllGroups();
            ViewBag.Permissions = _permissionService.GetAllPermissions();
            return View(new InviteStaffDto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("STAFF.INVITE")]
        public async Task<IActionResult> Invite(InviteStaffDto dto)
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var res = await _staffService.InviteStaffAsync(CurrentUserId, dto, baseUrl);
            if (!res.Success)
            {
                TempData["Error"] = res.Message;
                ViewBag.Groups = _permissionService.GetAllGroups();
                ViewBag.Permissions = _permissionService.GetAllPermissions();
                return View(dto);
            }

            TempData["Success"] = res.Message;
            return RedirectToAction(nameof(Index), new { tab = "invitations" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("STAFF.INVITE")]
        public async Task<IActionResult> ResendInvite(int id)
        {
            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var res = await _staffService.ResendInvitationAsync(CurrentUserId, id, baseUrl);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Index), new { tab = "invitations" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("STAFF.INVITE")]
        public IActionResult RevokeInvite(int id)
        {
            var res = _staffService.RevokeInvitation(CurrentUserId, id);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Index), new { tab = "invitations" });
        }

        [HttpGet]
        [RequirePermission("STAFF.VIEW")]
        public IActionResult InvitationDetail(int id)
        {
            var inv = _staffService.GetInvitationDetail(id);
            if (inv == null)
            {
                TempData["Error"] = "Không tìm thấy lời mời nhân sự.";
                return RedirectToAction(nameof(Index), new { tab = "invitations" });
            }

            if (inv.AcceptedUserId.HasValue)
            {
                return RedirectToAction(nameof(Detail), new { id = inv.AcceptedUserId.Value });
            }

            ViewBag.AllGroups = _permissionService.GetAllGroups();
            ViewBag.AllPermissions = _permissionService.GetAllPermissions();
            return View(inv);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("STAFF.PERMISSION_MANAGE")]
        public IActionResult UpdateInvitationPermissions(int invitationId, List<int> groupIds, List<int> permissionIds, List<int> delegatablePermissionIds)
        {
            var res = _staffService.UpdateInvitationPermissions(CurrentUserId, invitationId, groupIds, permissionIds, delegatablePermissionIds);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(InvitationDetail), new { id = invitationId });
        }

        [HttpGet]
        [RequirePermission("STAFF.VIEW")]
        public IActionResult Detail(int id)
        {
            var detail = _staffService.GetStaffDetail(id);
            if (detail == null)
            {
                TempData["Error"] = "Không tìm thấy nhân viên nội bộ.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.AllGroups = _permissionService.GetAllGroups();
            ViewBag.AllPermissions = _permissionService.GetAllPermissions();
            return View(detail);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("STAFF.INVITE")]
        public IActionResult ToggleStatus(int id)
        {
            var res = _staffService.ToggleStaffStatus(CurrentUserId, id);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Detail), new { id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("STAFF.PERMISSION_MANAGE")]
        public IActionResult AssignGroups(int staffUserId, List<int> groupIds)
        {
            var res = _permissionService.AssignStaffGroups(CurrentUserId, staffUserId, groupIds);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Detail), new { id = staffUserId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("STAFF.PERMISSION_MANAGE")]
        public IActionResult SavePermissions(int staffUserId, List<int> groupIds, List<int> permissionIds, List<int> delegatablePermissionIds)
        {
            var res = _permissionService.SaveStaffPermissions(CurrentUserId, staffUserId, groupIds, permissionIds, delegatablePermissionIds);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Detail), new { id = staffUserId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("STAFF.PERMISSION_MANAGE")]
        public IActionResult GrantDirectPermission(int staffUserId, int permissionId, bool canDelegate, int? durationDays)
        {
            var res = _permissionService.GrantDirectPermission(CurrentUserId, staffUserId, permissionId, canDelegate, durationDays);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Detail), new { id = staffUserId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("STAFF.PERMISSION_MANAGE")]
        public IActionResult ToggleDelegate(int directId, int staffUserId)
        {
            var res = _permissionService.ToggleDirectPermissionDelegate(CurrentUserId, directId);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Detail), new { id = staffUserId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("STAFF.PERMISSION_MANAGE")]
        public IActionResult RevokeDirect(int directId, int staffUserId)
        {
            var res = _permissionService.RevokeDirectPermission(CurrentUserId, directId);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Detail), new { id = staffUserId });
        }
    }
}

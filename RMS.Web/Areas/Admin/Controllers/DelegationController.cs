using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.BLL.Services;

namespace RMS.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "ADMIN,Admin")]
    public class DelegationController : Controller
    {
        private readonly IPermissionService _permissionService;
        private readonly IStaffService _staffService;

        public DelegationController(IPermissionService permissionService, IStaffService staffService)
        {
            _permissionService = permissionService;
            _staffService = staffService;
        }

        private int CurrentUserId => int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : 0;

        [HttpGet]
        public IActionResult Index()
        {
            var effective = _permissionService.GetEffectivePermissions(CurrentUserId);
            var delegatablePerms = effective.Details.Where(d => d.CanDelegate).ToList();
            var colleagues = _staffService.GetAllStaff()
                .Where(s => s.UserId != CurrentUserId && s.Status == "ACTIVE" && !s.IsSuperAdmin)
                .ToList();
            var myDelegations = _permissionService.GetMyDelegations(CurrentUserId);

            ViewBag.DelegatablePerms = delegatablePerms;
            ViewBag.Colleagues = colleagues;
            ViewBag.MyDelegations = myDelegations;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delegate(int targetStaffUserId, int permissionId, int? durationDays)
        {
            var res = _permissionService.DelegatePermission(CurrentUserId, targetStaffUserId, permissionId, durationDays);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Revoke(int id)
        {
            var res = _permissionService.RevokeDelegation(CurrentUserId, id);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Index));
        }
    }
}

using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.BLL.Services;
using RMS.Web.Security;

namespace RMS.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "ADMIN,Admin")]
    public class PermissionRequestController : Controller
    {
        private readonly IPermissionService _permissionService;

        public PermissionRequestController(IPermissionService permissionService)
        {
            _permissionService = permissionService;
        }

        private int CurrentUserId => int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : 0;

        [HttpGet]
        public IActionResult Index(string tab = null)
        {
            bool canManage = _permissionService.HasPermission(CurrentUserId, "STAFF.PERMISSION_MANAGE");
            if (string.IsNullOrEmpty(tab))
            {
                tab = canManage ? "pending" : "my";
            }

            var myRequests = _permissionService.GetPermissionRequests(CurrentUserId);
            var allRequests = canManage ? _permissionService.GetPermissionRequests(null) : new System.Collections.Generic.List<RMS.BLL.DTOs.PermissionRequestItemDto>();

            ViewBag.CanManage = canManage;
            ViewBag.Tab = tab;
            ViewBag.MyRequests = myRequests;
            ViewBag.AllRequests = allRequests;
            ViewBag.AllPermissions = _permissionService.GetAllPermissions();
            ViewBag.PendingCount = allRequests.Count(r => r.Status == "PENDING");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Submit(int permissionId, string reason, bool requestCanDelegate, int? requestedDays)
        {
            var res = _permissionService.SubmitPermissionRequest(CurrentUserId, permissionId, reason, requestCanDelegate, requestedDays);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Index), new { tab = "my" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequirePermission("STAFF.PERMISSION_MANAGE")]
        public IActionResult Review(int requestId, bool approve, bool grantCanDelegate, int? grantDays, string reviewNote)
        {
            var res = _permissionService.ReviewPermissionRequest(CurrentUserId, requestId, approve, grantCanDelegate, grantDays, reviewNote);
            TempData[res.Success ? "Success" : "Error"] = res.Message;
            return RedirectToAction(nameof(Index), new { tab = "pending" });
        }
    }
}

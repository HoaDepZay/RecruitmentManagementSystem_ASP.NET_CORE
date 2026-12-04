using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.BLL.Services;

namespace RMS.Web.Areas.Employer.Controllers
{
    [Area("Employer")]
    [Authorize(Roles = "EMPLOYER,Employer")]
    public class NotificationController : Controller
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpGet]
        public async Task<IActionResult> Recent(int take = 15)
        {
            var userId = GetCurrentUserId();
            if (userId <= 0) return Unauthorized();

            var summary = await _notificationService.GetUserNotificationsAsync(userId, take);
            return Json(new
            {
                success = true,
                unreadCount = summary.UnreadCount,
                items = summary.Items
            });
        }

        [HttpPost]
        public async Task<IActionResult> MarkRead(int id)
        {
            var userId = GetCurrentUserId();
            if (userId <= 0) return Unauthorized();

            var ok = await _notificationService.MarkAsReadAsync(id, userId);
            var unreadCount = await _notificationService.GetUnreadCountAsync(userId);
            return Json(new { success = ok, unreadCount });
        }

        [HttpPost]
        public async Task<IActionResult> MarkAllRead()
        {
            var userId = GetCurrentUserId();
            if (userId <= 0) return Unauthorized();

            var updated = await _notificationService.MarkAllAsReadAsync(userId);
            return Json(new { success = true, updated, unreadCount = 0 });
        }

        private int GetCurrentUserId()
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(userIdStr, out int userId) ? userId : 0;
        }
    }
}

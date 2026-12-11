using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.BLL.DTOs;
using RMS.BLL.Services;

using RMS.Web.Security;

namespace RMS.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "ADMIN,Admin")]
    [RequirePermission("PLAN.MANAGE")]
    public class SubscriptionPlanController : Controller
    {
        private readonly ISubscriptionService _subscriptionService;

        public SubscriptionPlanController(ISubscriptionService subscriptionService)
        {
            _subscriptionService = subscriptionService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var plans = _subscriptionService.GetAllPlans(includeInactive: true);
            return View(plans);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(SaveSubscriptionPlanDto dto)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Thông tin gói dịch vụ không hợp lệ.";
                return RedirectToAction(nameof(Index));
            }

            var res = _subscriptionService.SavePlan(dto);
            if (res.Success) TempData["Success"] = res.Message;
            else TempData["Error"] = res.Message;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleActive(int id)
        {
            var res = _subscriptionService.TogglePlanActive(id);
            if (res.Success) TempData["Success"] = res.Message;
            else TempData["Error"] = res.Message;

            return RedirectToAction(nameof(Index));
        }
    }
}

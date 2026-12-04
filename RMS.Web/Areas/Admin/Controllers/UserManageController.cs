using System;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.Core.Entities;
using RMS.Core.Interfaces;

namespace RMS.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "ADMIN,Admin")]
    public class UserManageController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserManageController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public IActionResult Index(string role = null, string search = null)
        {
            var users = _unitOfWork.Users.GetAll().Where(u => !u.IsDeleted).ToList();

            if (!string.IsNullOrEmpty(role))
            {
                users = users.Where(u => u.Role.Equals(role, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                users = users.Where(u => u.Email != null && u.Email.ToLower().Contains(term)).ToList();
            }

            users = users.OrderByDescending(u => u.CreatedAt).ToList();

            ViewBag.CurrentRole = role;
            ViewBag.Search = search;
            ViewBag.TotalCount = users.Count;

            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleBlock(int id)
        {
            var user = _unitOfWork.Users.GetById(id);
            if (user == null || user.IsDeleted)
            {
                TempData["Error"] = "Người dùng không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentEmail = User.FindFirstValue(ClaimTypes.Email) ?? User.Identity?.Name;
            if ((currentUserId != null && user.Id.ToString() == currentUserId) ||
                (!string.IsNullOrEmpty(currentEmail) && string.Equals(user.Email, currentEmail, StringComparison.OrdinalIgnoreCase)))
            {
                TempData["Error"] = "Không thể tự khóa tài khoản của chính mình.";
                return RedirectToAction(nameof(Index));
            }

            if (string.Equals(user.Role, "ADMIN", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Không thể khóa tài khoản Quản trị viên hệ thống.";
                return RedirectToAction(nameof(Index));
            }

            if (user.Status == "BLOCKED")
            {
                user.Status = "ACTIVE";
                TempData["Success"] = $"Đã mở khóa tài khoản {user.Email}.";
            }
            else
            {
                user.Status = "BLOCKED";
                TempData["Success"] = $"Đã khóa tài khoản {user.Email}.";
            }

            user.UpdatedAt = DateTime.Now;
            _unitOfWork.Users.Update(user);
            _unitOfWork.Complete();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult VerifyEmail(int id)
        {
            var user = _unitOfWork.Users.GetById(id);
            if (user == null || user.IsDeleted)
            {
                TempData["Error"] = "Người dùng không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            user.IsEmailVerified = true;
            user.Status = "ACTIVE";
            user.UpdatedAt = DateTime.Now;
            _unitOfWork.Users.Update(user);
            _unitOfWork.Complete();

            TempData["Success"] = $"Đã xác thực email thủ công cho {user.Email}.";
            return RedirectToAction(nameof(Index));
        }
    }
}

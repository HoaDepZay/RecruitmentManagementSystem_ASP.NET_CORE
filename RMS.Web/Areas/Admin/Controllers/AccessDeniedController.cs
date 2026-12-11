using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RMS.BLL.Services;

namespace RMS.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "ADMIN,Admin")]
    public class AccessDeniedController : Controller
    {
        private readonly IPermissionService _permissionService;

        public AccessDeniedController(IPermissionService permissionService)
        {
            _permissionService = permissionService;
        }

        [HttpGet]
        public IActionResult Index(string code = null)
        {
            var perm = string.IsNullOrWhiteSpace(code)
                ? null
                : _permissionService.GetAllPermissions().FirstOrDefault(p => p.Code == code);
            ViewBag.Code = code;
            ViewBag.Permission = perm;
            return View();
        }
    }
}

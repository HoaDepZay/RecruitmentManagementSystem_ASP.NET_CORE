using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using RMS.BLL.Services;

namespace RMS.Web.Security
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class RequirePermissionAttribute : TypeFilterAttribute
    {
        public RequirePermissionAttribute(string permissionCode) : base(typeof(RequirePermissionFilter))
        {
            Arguments = new object[] { permissionCode };
        }
    }

    public class RequirePermissionFilter : IAuthorizationFilter
    {
        private readonly string _permissionCode;

        public RequirePermissionFilter(string permissionCode)
        {
            _permissionCode = permissionCode;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;
            if (user?.Identity?.IsAuthenticated != true)
            {
                context.Result = new RedirectToActionResult("Login", "Auth", new { area = "" });
                return;
            }

            if (!user.IsInRole("ADMIN") && !user.IsInRole("Admin"))
            {
                context.Result = new ForbidResult();
                return;
            }

            var uidStr = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(uidStr, out int userId))
            {
                context.Result = new RedirectToActionResult("Login", "Auth", new { area = "" });
                return;
            }

            var permService = context.HttpContext.RequestServices.GetRequiredService<IPermissionService>();
            if (!permService.HasPermission(userId, _permissionCode))
            {
                bool isAjax = string.Equals(context.HttpContext.Request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase);
                if (isAjax)
                {
                    context.Result = new JsonResult(new { success = false, message = $"Bạn không có quyền '{_permissionCode}' để thực hiện thao tác này." })
                    {
                        StatusCode = 403
                    };
                }
                else
                {
                    context.Result = new RedirectToActionResult("Index", "AccessDenied", new { area = "Admin", code = _permissionCode });
                }
            }
        }
    }
}

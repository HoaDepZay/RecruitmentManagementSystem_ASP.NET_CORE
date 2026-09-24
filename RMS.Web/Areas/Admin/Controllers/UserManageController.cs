using Microsoft.AspNetCore.Mvc;
namespace RMS.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class UserManageController : Controller
{
    public IActionResult Index() => View();
}

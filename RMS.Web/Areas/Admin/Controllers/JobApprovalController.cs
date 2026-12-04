using Microsoft.AspNetCore.Mvc;
namespace RMS.Web.Areas.Admin.Controllers;

[Area("Admin")]
public class JobApprovalController : Controller
{
    public IActionResult Index() => View();
}

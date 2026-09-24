using Microsoft.AspNetCore.Mvc;
namespace RMS.Web.Areas.Employer.Controllers;

[Area("Employer")]
public class JobController : Controller
{
    public IActionResult Index() => View();
}

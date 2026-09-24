using Microsoft.AspNetCore.Mvc;
namespace RMS.Web.Areas.Employer.Controllers;

[Area("Employer")]
public class CompanyProfileController : Controller
{
    public IActionResult Index() => View();
}

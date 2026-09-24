using Microsoft.AspNetCore.Mvc;
namespace RMS.Web.Controllers;

public class CompanyController : Controller
{
    public IActionResult Index() => View();
}

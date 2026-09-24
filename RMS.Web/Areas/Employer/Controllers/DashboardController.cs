using Microsoft.AspNetCore.Mvc;

namespace RMS.Web.Areas.Employer.Controllers
{
    [Area("Employer")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

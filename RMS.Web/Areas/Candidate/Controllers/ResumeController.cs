using Microsoft.AspNetCore.Mvc;
namespace RMS.Web.Areas.Candidate.Controllers;

[Area("Candidate")]
public class ResumeController : Controller
{
    public IActionResult Index() => View();
}

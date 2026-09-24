using Microsoft.AspNetCore.Mvc;
using RMS.Core.Interfaces;
using System.Linq;
using System.Data.Entity;

namespace RMS.Web.Controllers;

public class HomeController : Controller
{
    private readonly IUnitOfWork _unitOfWork;

    public HomeController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public IActionResult Index()
    {
        // Get 6 latest jobs
        var jobs = _unitOfWork.Jobs.GetAll()
                    // If we want Eager Loading in EF6 (but GetAll returns IEnumerable, so we might need context directly, but let's just get them and load relations if needed, or map to ViewModel)
                    .OrderByDescending(j => j.Deadline)
                    .Take(6)
                    .ToList();

        return View(jobs);
    }
}

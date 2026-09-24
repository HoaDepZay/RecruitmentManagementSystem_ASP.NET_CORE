using Microsoft.AspNetCore.Mvc;
using RMS.Core.Interfaces;
using System.Linq;

namespace RMS.Web.Controllers;

public class JobController : Controller
{
    private readonly IUnitOfWork _unitOfWork;

    public JobController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public IActionResult Index(string q = "", string location = "")
    {
        var query = _unitOfWork.Jobs.GetAll();

        if (!string.IsNullOrEmpty(q))
        {
            query = query.Where(j => j.Title.ToLower().Contains(q.ToLower()));
        }

        var jobs = query.OrderByDescending(j => j.Deadline).ToList();
        
        return View(jobs);
    }

    public IActionResult Detail(string id)
    {
        if (string.IsNullOrEmpty(id)) return RedirectToAction("Index");

        // Assuming GetById works with the string ID
        var job = _unitOfWork.Jobs.GetById(id);
        if (job == null) return NotFound();

        return View(job);
    }

    [HttpGet]
    public IActionResult Apply(string id)
    {
        if (!User.Identity.IsAuthenticated)
        {
            return Redirect($"/Auth/Login?returnUrl=/Job/Detail/{id}");
        }

        var job = _unitOfWork.Jobs.GetById(id);
        if (job == null) return NotFound();

        return View(job); // Render an apply form
    }

    [HttpPost]
    public IActionResult Apply(string id, string coverLetter)
    {
        // TODO: Save application to database
        // var cvId = ... get current candidate's CV
        // var app = new Application { JobId = id, CvId = cvId, CoverLetter = coverLetter, Status = "Pending" };
        // _unitOfWork.Applications.Add(app);
        // _unitOfWork.Complete();
        
        TempData["SuccessMessage"] = "Ứng tuyển thành công!";
        return RedirectToAction("Detail", new { id = id });
    }
}

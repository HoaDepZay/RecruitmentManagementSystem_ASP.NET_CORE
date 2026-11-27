using Microsoft.AspNetCore.Mvc;
using RMS.Core.Interfaces;
using System;
using System.Linq;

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
        var jobs = _unitOfWork.Jobs.GetAll()
            .Where(j => !j.IsDeleted && j.Status == "PUBLISHED")
            .OrderByDescending(j => j.CreatedAt)
            .Take(6)
            .ToList();

        var companyIds = jobs.Select(j => j.CompanyId).Distinct().ToList();
        var companies = _unitOfWork.Companies.GetAll()
            .Where(c => companyIds.Contains(c.Id))
            .ToDictionary(c => c.Id);

        var jobIds = jobs.Select(j => j.Id).ToList();
        var jobLocations = _unitOfWork.JobLocations.GetAll()
            .Where(jl => jobIds.Contains(jl.JobId))
            .ToList();
        var allLocations = _unitOfWork.Locations.GetAll().ToDictionary(l => l.Id, l => l.Name);

        var locNamesByJob = jobLocations
            .GroupBy(jl => jl.JobId)
            .ToDictionary(
                g => g.Key,
                g => string.Join(", ", g.Where(x => allLocations.ContainsKey(x.LocationId)).Select(x => allLocations[x.LocationId]))
            );

        ViewBag.Companies = companies;
        ViewBag.JobLocations = locNamesByJob;

        return View(jobs);
    }
}

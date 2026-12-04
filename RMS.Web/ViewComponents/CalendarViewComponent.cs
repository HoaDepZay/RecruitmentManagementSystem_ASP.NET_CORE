using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using RMS.Web.ViewModels;

namespace RMS.Web.ViewComponents
{
    public sealed class CalendarViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(IEnumerable<CalendarEventViewModel> events, DateTime? initialDate = null)
        {
            var viewModel = new CalendarComponentViewModel
            {
                Events = events?.OrderBy(item => item.StartsAt).ToList() ?? new List<CalendarEventViewModel>(),
                InitialDate = initialDate?.Date ?? DateTime.Today
            };

            return View(viewModel);
        }
    }
}

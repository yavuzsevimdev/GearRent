using GearRent.Web.Areas.Admin.Models.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GearRent.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        public IActionResult Index(string? range, DateTime? startDate, DateTime? endDate)
        {
            var today = DateTime.Today;

            range = range?.ToLowerInvariant();

            DateTime filterStartDate;
            DateTime filterEndDate = today;

            switch (range)
            {
                case "today":
                    filterStartDate = today;
                    break;

                case "7d":
                    filterStartDate = today.AddDays(-6);
                    break;

                case "30d":
                    filterStartDate = today.AddDays(-29);
                    break;

                case "90d":
                    filterStartDate = today.AddDays(-89);
                    break;

                case "year":
                    filterStartDate = new DateTime(today.Year, 1, 1);
                    break;

                case "custom":
                    if (!startDate.HasValue || !endDate.HasValue ||
                        startDate.Value.Date > endDate.Value.Date ||
                        endDate.Value.Date > today)
                    {
                        range = "7d";
                        filterStartDate = today.AddDays(-6);
                    }
                    else
                    {
                        filterStartDate = startDate.Value.Date;
                        filterEndDate = endDate.Value.Date;
                    }
                    break;

                default:
                    range = "7d";
                    filterStartDate = today.AddDays(-6);
                    break;
            }

            var model = new DashboardFilterViewModel
            {
                Range = range ?? "7d",
                StartDate = filterStartDate,
                EndDate = filterEndDate
            };

            return View(model);
        }
    }
}
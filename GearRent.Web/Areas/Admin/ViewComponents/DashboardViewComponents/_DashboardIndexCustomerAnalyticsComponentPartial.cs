using GearRent.Web.Areas.Admin.Models.Dashboard;
using GearRent.Web.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace GearRent.Web.Areas.Admin.ViewComponents.DashboardViewComponents
{
    public class _DashboardIndexCustomerAnalyticsComponentPartial : ViewComponent
    {
        private readonly IDashboardService _dashboardService;

        public _DashboardIndexCustomerAnalyticsComponentPartial(
            IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public async Task<IViewComponentResult> InvokeAsync(
            DashboardFilterViewModel filter)
        {
            var grouping = HttpContext.Request.Query["customerGrouping"]
                .FirstOrDefault() ?? "weekly";

            var model = await _dashboardService.GetCustomerAnalyticsAsync(
                filter,
                grouping
            );

            return View(model);
        }
    }
}

using GearRent.Web.Areas.Admin.Models.Dashboard;
using GearRent.Web.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace GearRent.Web.Areas.Admin.ViewComponents.DashboardViewComponents
{
    public class _DashboardIndexFinancialAnalyticsComponentPartial : ViewComponent
    {
        private readonly IDashboardService _dashboardService;

        public _DashboardIndexFinancialAnalyticsComponentPartial(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public async Task<IViewComponentResult> InvokeAsync(DashboardFilterViewModel filter)
        {
            var grouping = HttpContext.Request.Query["grouping"].ToString();

            if (string.IsNullOrWhiteSpace(grouping))
                grouping = "weekly";

            var model = await _dashboardService.GetFinancialAnalyticsAsync(filter, grouping);

            return View(model);
        }
    }
}

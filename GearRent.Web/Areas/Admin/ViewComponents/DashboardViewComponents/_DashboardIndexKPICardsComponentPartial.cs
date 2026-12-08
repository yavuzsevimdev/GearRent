using GearRent.Web.Areas.Admin.Models.Dashboard;
using GearRent.Web.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace GearRent.Web.Areas.Admin.ViewComponents.DashboardViewComponents
{
    public class _DashboardIndexKPICardsComponentPartial : ViewComponent
    {
        private readonly IDashboardService _dashboardService;

        public _DashboardIndexKPICardsComponentPartial(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public async Task<IViewComponentResult> InvokeAsync(DashboardFilterViewModel filter)
        {
            var model = await _dashboardService.GetKpiCardsAsync(filter);

            return View(model);
        }
    }
}

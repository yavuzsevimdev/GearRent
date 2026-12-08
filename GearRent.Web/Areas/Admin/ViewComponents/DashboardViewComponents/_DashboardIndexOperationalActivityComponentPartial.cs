using GearRent.Web.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace GearRent.Web.Areas.Admin.ViewComponents.DashboardViewComponents
{
    public class _DashboardIndexOperationalActivityComponentPartial : ViewComponent
    {
        private readonly IDashboardService _dashboardService;

        public _DashboardIndexOperationalActivityComponentPartial(
            IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = await _dashboardService.GetOperationalActivityAsync();

            return View(model);
        }
    }
}

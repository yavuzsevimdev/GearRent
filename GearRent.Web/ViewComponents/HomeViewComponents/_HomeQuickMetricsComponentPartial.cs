using GearRent.Web.Models.HomeViewModels;
using GearRent.Web.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace GearRent.Web.ViewComponents.HomeViewComponents
{
    public class _HomeQuickMetricsComponentPartial : ViewComponent
    {
        private readonly ICategoryService _categoryService;
        private readonly IEquipmentService _equipmentService;

        public _HomeQuickMetricsComponentPartial(ICategoryService categoryService, IEquipmentService equipmentService)
        {
            _categoryService = categoryService;
            _equipmentService = equipmentService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var equipments = await _equipmentService.GetAllAsync();
            var categories = await _categoryService.GetAllAsync();

            var activeEquipments = equipments
                .Where(x => x.IsActive)
                .ToList();

            var activeCategories = categories
                .Where(x => x.IsActive)
                .ToList();

            var model = new HomeQuickMetricsViewModel
            {
                TotalFleetUnits = activeEquipments.Sum(x => x.StockQuantity),

                TotalCategories = activeCategories.Count,

                TotalEquipmentModels = activeEquipments.Count,

                AverageDailyRate = activeEquipments.Any()
                    ? activeEquipments.Average(x => x.DailyPrice)
                    : 0
            };

            return View(model);
        }
    }
}

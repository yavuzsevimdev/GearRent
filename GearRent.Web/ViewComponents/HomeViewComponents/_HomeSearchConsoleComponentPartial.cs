using GearRent.Web.Models.EquipmentViewModels;
using GearRent.Web.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace GearRent.Web.ViewComponents.HomeViewComponents
{
    public class _HomeSearchConsoleComponentPartial : ViewComponent
    {
        private readonly ICategoryService _categoryService;

        public _HomeSearchConsoleComponentPartial(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _categoryService
                .GetCategoriesWithEquipmentCountAsync();

            var model = categories
                .Select(category => new EquipmentCategoryFilterViewModel
                {
                    Id = category.Id,
                    Name = category.Name,
                    EquipmentCount = category.EquipmentCount
                })
                .ToList();

            return View(model);
        }
    }
}

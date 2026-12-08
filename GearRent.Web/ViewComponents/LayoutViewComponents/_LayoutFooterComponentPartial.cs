using GearRent.Web.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace GearRent.Web.ViewComponents.LayoutViewComponents
{
    public class _LayoutFooterComponentPartial : ViewComponent
    {
        private readonly ICategoryService _categoryService;

        public _LayoutFooterComponentPartial(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _categoryService.GetCategoriesWithEquipmentCountAsync();

            var model = categories
                .Take(5)
                .ToList();

            return View(model);
        }
    }
}

using GearRent.Web.Models.HomeViewModels;
using GearRent.Web.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace GearRent.Web.ViewComponents.HomeViewComponents
{
    public class _HomeFeaturedCategoriesComponentPartial : ViewComponent
    {
        private readonly ICategoryService _categoryService;
        private readonly IEquipmentService _equipmentService;

        public _HomeFeaturedCategoriesComponentPartial(ICategoryService categoryService, IEquipmentService equipmentService)
        {
            _categoryService = categoryService;
            _equipmentService = equipmentService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = await _categoryService.GetAllAsync();
            categories = categories.Where(c => c.IsActive).OrderByDescending(c => c.CreatedDate).Take(6).ToList();
            List<HomeFeatauredCategoriesViewModel> viewModels = new List<HomeFeatauredCategoriesViewModel>();
            foreach (var category in categories)
            {
                var viewModel = new HomeFeatauredCategoriesViewModel
                {
                    CategoryId = category.Id,
                    Name = category.Name,
                    Description = category.Description,
                    ImageUrl = category.ImageUrl,
                    IsActive = category.IsActive,
                    CreatedDate = category.CreatedDate,
                    EquipmentCount = (await _equipmentService.GetByCategoryAsync(category.Id)).Count()
                };
                viewModels.Add(viewModel);
            }

            return View(viewModels);
        }
    }
}

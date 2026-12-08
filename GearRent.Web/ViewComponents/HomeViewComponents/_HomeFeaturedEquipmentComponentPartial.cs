using GearRent.Web.Models.EquipmentViewModels;
using GearRent.Web.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace GearRent.Web.ViewComponents.HomeViewComponents
{
    public class _HomeFeaturedEquipmentComponentPartial : ViewComponent
    {
        private readonly IEquipmentService _equipmentService;

        public _HomeFeaturedEquipmentComponentPartial(IEquipmentService equipmentService)
        {
            _equipmentService = equipmentService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var equipments = await _equipmentService
                .GetFeaturedEquipmentsAsync(4);

            var model = equipments.Select(item =>
                new EquipmentListViewModel
                {
                    Id = item.Id,
                    Name = item.Name,
                    Description = item.Description,
                    CategoryName = item.CategoryName,
                    DailyPrice = item.DailyPrice,
                    StockQuantity = item.StockQuantity,
                    ImageUrl = item.ImageUrl,
                    Specifications = item.Specifications
                }).ToList();

            return View(model);
        }
    }
}

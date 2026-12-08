using GearRent.Web.Areas.Admin.Models;
using GearRent.Web.DTOs.Equipment;
using GearRent.Web.Services.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GearRent.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class EquipmentController : Controller
    {
        private readonly IEquipmentService _equipmentService;
        private readonly ICategoryService _categoryService;

        public EquipmentController(IEquipmentService equipmentService, ICategoryService categoryService)
        {
            _equipmentService = equipmentService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var equipments = await _equipmentService.GetAllAsync();

            ViewBag.TotalEquipment = equipments.Count();
            ViewBag.ActiveEquipment = equipments.Count(x => x.IsActive);
            ViewBag.FleetUtilization = await _equipmentService.GetFleetUtilizationRateAsync();
            ViewBag.InactiveEquipment = equipments.Count(x => !x.IsActive);
            ViewBag.InactiveEquipmentRate = equipments.Count == 0
                    ? 0
                    : Math.Round((double)equipments.Count(x => !x.IsActive) / equipments.Count * 100, 1);
            ViewBag.TotalStock = equipments.Sum(x => x.StockQuantity);
            ViewBag.Categories = await _categoryService.GetAllAsync();
            ViewBag.EquipmentCategoryCount = equipments
                .Select(x => x.CategoryName)
                .Distinct()
                .Count();

            return View(equipments);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _categoryService.GetAllAsync();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateEquipmentDto createEquipmentDto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _categoryService.GetAllAsync();

                return View(createEquipmentDto);
            }

            await _equipmentService.CreateAsync(createEquipmentDto);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var equipment = await _equipmentService.GetByIdAsync(id);
            if (equipment == null) return NotFound();

            var model = new UpdateEquipmentDto
            {
                Id = equipment.Id,
                Name = equipment.Name,
                Description = equipment.Description,
                CategoryId = equipment.CategoryId,
                DailyPrice = equipment.DailyPrice,
                StockQuantity = equipment.StockQuantity,
                Images = equipment.Images,
                Specifications = equipment.Specifications,
                IsActive = equipment.IsActive
            };

            ViewBag.Categories = await _categoryService.GetAllAsync();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(UpdateEquipmentDto updateEquipmentDto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _categoryService.GetAllAsync();
                return View(updateEquipmentDto);
            }

            await _equipmentService.UpdateAsync(updateEquipmentDto);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Detail(string id)
        {
            var equipment = await _equipmentService.GetByIdAsync(id);

            if (equipment == null)
                return NotFound();

            var category = await _categoryService.GetByIdAsync(
                equipment.CategoryId
            );

            var model = new EquipmentDetailViewModel
            {
                Id = equipment.Id,
                Name = equipment.Name,
                Description = equipment.Description,
                CategoryName = category?.Name ?? "Unknown Category",
                DailyPrice = equipment.DailyPrice,
                StockQuantity = equipment.StockQuantity,
                IsActive = equipment.IsActive,
                CreatedDate = equipment.CreatedDate,
                Images = equipment.Images,
                Specifications = equipment.Specifications,

                // Rental modülü tamamlanana kadar geçici değerler
                CurrentlyAvailable = equipment.StockQuantity,
                ActiveCustomerLeases = 0,
                AvailabilityRatio = equipment.StockQuantity > 0 ? 100 : 0
            };

            return View(model);
        }

        public async Task<IActionResult> Delete(string id)
        {
            await _equipmentService.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}

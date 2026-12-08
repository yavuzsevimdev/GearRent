using GearRent.Web.DTOs.Equipment;
using GearRent.Web.Models.EquipmentViewModels;
using GearRent.Web.Services.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace GearRent.Web.Controllers
{
    public class EquipmentController : Controller
    {
        private readonly IEquipmentService _equipmentService;
        private readonly ICategoryService _categoryService;
        private readonly IRentalService _rentalService;

        public EquipmentController(IEquipmentService equipmentService, ICategoryService categoryService, IRentalService rentalService)
        {
            _equipmentService = equipmentService;
            _categoryService = categoryService;
            _rentalService = rentalService;
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] EquipmentFilterViewModel filterModel)
        {
            // Validate pagination
            filterModel.CurrentPage = Math.Max(1, filterModel.CurrentPage);
            filterModel.PageSize = Math.Clamp(filterModel.PageSize, 1, 50);

            // Validate price range
            if (filterModel.MinPrice.HasValue && filterModel.MaxPrice.HasValue && filterModel.MinPrice > filterModel.MaxPrice)
            {
                ModelState.AddModelError(string.Empty, "Minimum price cannot be greater than maximum price.");

                filterModel.MinPrice = null;
                filterModel.MaxPrice = null;
            }

            // Prepare filter DTO
            var filterDto = new EquipmentFilterDto
            {
                Search = filterModel.Search,
                CategoryId = filterModel.CategoryId,
                MinPrice = filterModel.MinPrice,
                MaxPrice = filterModel.MaxPrice,
                InStockOnly = filterModel.InStockOnly,
                SortBy = filterModel.SortBy,
                Page = filterModel.CurrentPage,
                PageSize = filterModel.PageSize,
                StartDate = filterModel.StartDate,
                EndDate = filterModel.EndDate,
            };

            // Get filtered equipment
            var equipmentResult = await _equipmentService.GetFilteredAsync(filterDto);

            // Get active categories with equipment counts
            var categories = await _categoryService.GetCategoriesWithEquipmentCountAsync();

            // Map equipment DTOs to ViewModels
            filterModel.Equipments = equipmentResult.Items
                .Select(item => new EquipmentListViewModel
                {
                    Id = item.Id,
                    Name = item.Name,
                    Description = item.Description,
                    CategoryName = item.CategoryName,
                    DailyPrice = item.DailyPrice,
                    StockQuantity = item.StockQuantity,
                    ImageUrl = item.Images?.FirstOrDefault(),
                    Specifications = item.Specifications ?? new()
                })
                .ToList();

            // Map category DTOs to ViewModels
            filterModel.Categories = categories
                .Select(category => new EquipmentCategoryFilterViewModel
                {
                    Id = category.Id,
                    Name = category.Name,
                    EquipmentCount = category.EquipmentCount
                })
                .ToList();

            // Pagination information
            filterModel.TotalCount = (int)equipmentResult.TotalCount;

            return View(filterModel);
        }


        [HttpGet]
        public async Task<IActionResult> Detail(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            // Get equipment details
            var equipment = await _equipmentService.GetByIdAsync(id);

            if (equipment == null)
                return NotFound();

            // Get other equipment from the same category
            var relatedEquipments = await _equipmentService
                .GetByCategoryAsync(equipment.CategoryId);

            // Exclude current equipment and get maximum 3 items
            ViewBag.RelatedEquipments = relatedEquipments
                .Where(x => x.Id != id)
                .Take(3)
                .ToList();

            return View(equipment);
        }

        [HttpGet]
        public async Task<IActionResult> AvailableStock(string id, DateTime startDate, DateTime endDate)
        {
            try
            {
                var availableStock = await _rentalService.GetAvailableStockAsync(
                    id,
                    startDate,
                    endDate);

                return Json(new
                {
                    success = true,
                    availableStock
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}

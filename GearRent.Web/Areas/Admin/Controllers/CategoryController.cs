using AutoMapper;
using GearRent.Web.DTOs.Category;
using GearRent.Web.Services.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GearRent.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CategoryController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IEquipmentService _equipmentService;
        private readonly IMapper _mapper;

        public CategoryController(ICategoryService categoryService, IMapper mapper, IEquipmentService equipmentService)
        {
            _categoryService = categoryService;
            _mapper = mapper;
            _equipmentService = equipmentService;
        }

        public async Task<IActionResult> Index()
        {
            var values = await _categoryService.GetAllAsync();
                
            ViewBag.TotalCategoryCount = values.Count();
            ViewBag.ActiveCategoryCount = values.Count(x => x.IsActive);
            ViewBag.InactiveCategoryCount = values.Count(x => !x.IsActive);
            return View(values);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCategoryDto createCategoryDto)
        {
            if (!ModelState.IsValid)
            {
                return View(createCategoryDto);
            }

            await _categoryService.CreateAsync(createCategoryDto);
            TempData["SuccessMessage"] = "Kategori başarıyla oluşturuldu.";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var category = await _categoryService.GetByIdAsync(id);

            if (category == null)
                return NotFound();

            return View(_mapper.Map<UpdateCategoryDto>(category));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateCategoryDto updateCategoryDto)
        {
            if (!ModelState.IsValid)
                return View(updateCategoryDto);

            await _categoryService.UpdateAsync(updateCategoryDto);

            TempData["SuccessMessage"] = "Category updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Detail(string id)
        {
            var category = await _categoryService.GetByIdAsync(id);
            if (category == null)
                return NotFound();

            ViewBag.UtilizationRate = await _categoryService.GetUtilizationRateAsync(id);
            ViewBag.AverageDailyRate = await _categoryService.GetAverageDailyRateAsync(id);
            ViewBag.PrimaryHub = "Not Assigned";

            ViewBag.totalEquipmentCount = (await _equipmentService.GetAllAsync()).Count(x => x.Id == category.Id);
            ViewBag.activeEquipmentCount = (await _equipmentService.GetAllAsync()).Count(x => x.Id == category.Id && x.IsActive);
            ViewBag.inactiveEquipmentCount = (await _equipmentService.GetAllAsync()).Count(x => x.Id == category.Id && !x.IsActive);

            ViewBag.Equipments = await _categoryService.GetEquipmentsByCategoryAsync(id);

            return View(_mapper.Map<CategoryListDto>(category));
        }

        public async Task<IActionResult> ChangeStatus(string id)
        {
            var value = await _categoryService.GetByIdAsync(id);
            value.IsActive = !value.IsActive;
            await _categoryService.UpdateAsync(_mapper.Map<UpdateCategoryDto>(value));
            return RedirectToAction("Index");
        }
    }
}

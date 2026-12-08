using GearRent.Web.DTOs.Category;
using GearRent.Web.DTOs.Equipment;

namespace GearRent.Web.Services.Abstract
{
    public interface ICategoryService
    {
        Task<List<CategoryListDto>> GetAllAsync();

        Task<CategoryListDto> GetByIdAsync(string id);

        Task CreateAsync(CreateCategoryDto dto);

        Task UpdateAsync(UpdateCategoryDto dto);

        Task DeleteAsync(string id);

        Task<double> GetUtilizationRateAsync(string categoryId);

        Task<decimal> GetAverageDailyRateAsync(string categoryId);

        Task<List<EquipmentListDto>> GetEquipmentsByCategoryAsync(string categoryId);

        Task<List<CategoryEquipmentCountDto>> GetCategoriesWithEquipmentCountAsync();
    }
}

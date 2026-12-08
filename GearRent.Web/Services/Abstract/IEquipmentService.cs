using GearRent.Web.DTOs.Common;
using GearRent.Web.DTOs.Equipment;

namespace GearRent.Web.Services.Abstract
{
    public interface IEquipmentService
    {
        Task<List<EquipmentListDto>> GetAllAsync();

        Task<EquipmentListDto> GetByIdAsync(string id);

        Task CreateAsync(CreateEquipmentDto dto);

        Task UpdateAsync(UpdateEquipmentDto dto);

        Task DeleteAsync(string id);

        Task<List<EquipmentListDto>> GetByCategoryAsync(string categoryId);

        Task<double> GetFleetUtilizationRateAsync();

        Task<PagedResultDto<EquipmentListDto>> GetFilteredAsync(EquipmentFilterDto filterDto);

        Task<List<EquipmentListDto>> GetFeaturedEquipmentsAsync(int count = 4);
    }
}

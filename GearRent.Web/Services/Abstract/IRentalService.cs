using GearRent.Web.DTOs.Rental;
using GearRent.Web.Entities;
using GearRent.Web.Models.RentalViewModels;

namespace GearRent.Web.Services.Abstract
{
    public interface IRentalService
    {
        Task CreateAsync(CreateRentalViewModel model, string userId);
        Task<List<MyRentalDto>> GetMyRentalsAsync(string userId);
        Task<bool> CancelMyRentalAsync(string rentalId, string userId);
        Task<List<AdminRentalDto>> GetAllForAdminAsync();
        Task<(bool Success, string Message)> ReviewAsync(string rentalId, RentalStatus newStatus, string? adminNote, string actorUserId);
        Task<AdminRentalDto?> GetByIdForAdminAsync(string id);
        Task<int> GetAvailableStockAsync(string equipmentId, DateTime startDate, DateTime endDate);
        Task<List<AdminRentalDto>> GetUserRentalsForAdminAsync(string userId);
    }
}

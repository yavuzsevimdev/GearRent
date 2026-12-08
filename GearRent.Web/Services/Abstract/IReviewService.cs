using GearRent.Web.DTOs.Review;

namespace GearRent.Web.Services.Abstract
{
    public interface IReviewService
    {
        Task CreateAsync(CreateReviewDto dto);
        Task<List<ReviewListDto>> GetApprovedReviewsAsync();
        Task<List<ReviewListDto>> GetAllAsync();
        Task ApproveAsync(string id);
        Task DeleteAsync(string id);
    }
}

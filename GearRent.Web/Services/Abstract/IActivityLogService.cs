using GearRent.Web.Entities;

namespace GearRent.Web.Services.Abstract
{
    public interface IActivityLogService
    {
        Task CreateAsync(ActivityLog activityLog);

        Task<List<ActivityLog>> GetRecentActivitiesAsync(int count = 10);
        Task<List<ActivityLog>> GetUserActivitiesAsync(string userId);
    }
}

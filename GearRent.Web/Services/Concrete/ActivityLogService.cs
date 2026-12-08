using GearRent.Web.Data;
using GearRent.Web.Entities;
using GearRent.Web.Services.Abstract;
using MongoDB.Driver;

namespace GearRent.Web.Services.Concrete
{
    public class ActivityLogService : IActivityLogService
    {
        private readonly MongoDbContext _context;

        public ActivityLogService(MongoDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(ActivityLog activityLog)
        {
            activityLog.CreatedDate = DateTime.UtcNow;

            await _context.ActivityLogs.InsertOneAsync(activityLog);
        }

        public async Task<List<ActivityLog>> GetRecentActivitiesAsync(int count = 10)
        {
            return await _context.ActivityLogs
                .Find(_ => true)
                .SortByDescending(x => x.CreatedDate)
                .Limit(count)
                .ToListAsync();
        }

        public async Task<List<ActivityLog>> GetUserActivitiesAsync(string userId)
        {
            return await _context.ActivityLogs
                .Find(x =>
                    x.CustomerId == userId ||
                    x.ActorUserId == userId)
                .SortByDescending(x => x.CreatedDate)
                .ToListAsync();
        }
    }
}

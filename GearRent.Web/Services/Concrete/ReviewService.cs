using GearRent.Web.Data;
using GearRent.Web.DTOs.Review;
using GearRent.Web.Entities;
using GearRent.Web.Services.Abstract;
using MongoDB.Driver;

namespace GearRent.Web.Services.Concrete
{
    public class ReviewService : IReviewService
    {
        private readonly MongoDbContext _context;

        public ReviewService(MongoDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(CreateReviewDto dto)
        {
            var review = new Review
            {
                UserId = dto.UserId,
                UserName = dto.UserName,
                Subject = dto.Subject,
                Message = dto.Message,
                Rating = dto.Rating,
                IsApproved = false,
                CreatedDate = DateTime.UtcNow
            };

            await _context.Reviews.InsertOneAsync(review);
        }

        public async Task<List<ReviewListDto>> GetApprovedReviewsAsync()
        {
            var reviews = await _context.Reviews
                .Find(x => x.IsApproved)
                .SortByDescending(x => x.CreatedDate)
                .ToListAsync();

            return reviews.Select(MapToDto).ToList();
        }

        public async Task<List<ReviewListDto>> GetAllAsync()
        {
            var reviews = await _context.Reviews
                .Find(_ => true)
                .SortByDescending(x => x.CreatedDate)
                .ToListAsync();

            return reviews.Select(MapToDto).ToList();
        }

        public async Task ApproveAsync(string id)
        {
            var filter = Builders<Review>.Filter.Eq(x => x.Id, id);

            var update = Builders<Review>.Update
                .Set(x => x.IsApproved, true);

            await _context.Reviews.UpdateOneAsync(filter, update);
        }

        private static ReviewListDto MapToDto(Review review)
        {
            return new ReviewListDto
            {
                Id = review.Id,
                UserName = review.UserName,
                Subject = review.Subject,
                Message = review.Message,
                Rating = review.Rating,
                CreatedDate = review.CreatedDate,
                IsApproved = review.IsApproved
            };
        }

        public async Task DeleteAsync(string id)
        {
            var filter = Builders<Review>.Filter.Eq(x => x.Id, id);
            await _context.Reviews.DeleteOneAsync(filter);
        }
    }
}

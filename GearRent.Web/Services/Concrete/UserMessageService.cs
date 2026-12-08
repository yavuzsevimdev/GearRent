using GearRent.Web.Data;
using GearRent.Web.DTOs.UserMessage;
using GearRent.Web.Entities;
using GearRent.Web.Services.Abstract;
using MongoDB.Driver;

namespace GearRent.Web.Services.Concrete
{
    public class UserMessageService : IUserMessageService
    {
        private readonly MongoDbContext _context;

        public UserMessageService(MongoDbContext context)
        {
            _context = context;
        }

        public async Task CreateAsync(CreateUserMessageDto dto)
        {
            var userMessage = new UserMessage
            {
                UserId = dto.UserId,
                UserName = dto.UserName,
                Email = dto.Email,
                Subject = dto.Subject,
                Category = dto.Category,
                Message = dto.Message
            };

            await _context.UserMessages.InsertOneAsync(userMessage);
        }

        public async Task<List<UserMessageListDto>> GetAllAsync()
        {
            var messages = await _context.UserMessages
                .Find(_ => true)
                .SortByDescending(x => x.CreatedDate)
                .ToListAsync();

            return messages.Select(x => new UserMessageListDto
            {
                Id = x.Id,
                UserName = x.UserName,
                Subject = x.Subject,
                Category = x.Category,
                Message = x.Message,
                CreatedDate = x.CreatedDate
            }).ToList();
        }
    }
}

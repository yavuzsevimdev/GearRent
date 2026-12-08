using GearRent.Web.DTOs.UserMessage;

namespace GearRent.Web.Services.Abstract
{
    public interface IUserMessageService
    {
        Task CreateAsync(CreateUserMessageDto dto);
        Task<List<UserMessageListDto>> GetAllAsync();
    }
}

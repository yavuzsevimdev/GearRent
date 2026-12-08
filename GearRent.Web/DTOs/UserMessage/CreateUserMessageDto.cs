namespace GearRent.Web.DTOs.UserMessage
{
    public class CreateUserMessageDto
    {
        public string UserId { get; set; }

        public string UserName { get; set; }

        public string Email { get; set; }

        public string Subject { get; set; }

        public string Category { get; set; }

        public string Message { get; set; }
    }
}

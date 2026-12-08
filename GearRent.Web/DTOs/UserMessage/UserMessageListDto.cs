namespace GearRent.Web.DTOs.UserMessage
{
    public class UserMessageListDto
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string Subject { get; set; }
        public string Category { get; set; }
        public string Message { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}

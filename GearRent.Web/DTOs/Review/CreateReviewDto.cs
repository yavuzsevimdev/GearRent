namespace GearRent.Web.DTOs.Review
{
    public class CreateReviewDto
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public int Rating { get; set; }
    }
}

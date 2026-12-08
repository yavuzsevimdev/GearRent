namespace GearRent.Web.Models.ReviewViewModels
{
    public class ReviewListViewModel
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string Subject { get; set; }
        public string Message { get; set; }
        public int Rating { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}

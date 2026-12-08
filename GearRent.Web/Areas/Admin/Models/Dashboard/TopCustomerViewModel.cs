namespace GearRent.Web.Areas.Admin.Models.Dashboard
{
    public class TopCustomerViewModel
    {
        public string UserId { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public int TotalRequests { get; set; }

        public int ApprovedRequests { get; set; }

        public decimal ApprovedValue { get; set; }

        public DateTime? LastRentalDate { get; set; }
    }
}

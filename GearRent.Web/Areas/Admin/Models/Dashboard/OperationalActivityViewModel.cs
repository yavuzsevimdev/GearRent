namespace GearRent.Web.Areas.Admin.Models.Dashboard
{
    public class OperationalActivityViewModel
    {
        public int PendingCount { get; set; }

        public List<RecentRentalViewModel> RecentRentals { get; set; } = new();

        public List<PendingRentalViewModel> PendingRentals { get; set; } = new();

        public List<RecentActivityViewModel> RecentActivities { get; set; } = new();

        public List<UpcomingRentalViewModel> UpcomingRentals { get; set; } = new();
    }

    public class RecentRentalViewModel
    {
        public string RentalId { get; set; }
        public string CustomerName { get; set; }
        public string EquipmentName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; }
    }

    public class PendingRentalViewModel
    {
        public string RentalId { get; set; }
        public string CustomerName { get; set; }
        public string EquipmentName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
    }

    public class RecentActivityViewModel
    {
        public string ActivityType { get; set; }
        public string ActorName { get; set; }
        public string CustomerName { get; set; }
        public string EquipmentName { get; set; }
        public int? Quantity { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class UpcomingRentalViewModel
    {
        public string RentalId { get; set; }
        public string CustomerName { get; set; }
        public string EquipmentName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Quantity { get; set; }
    }
}

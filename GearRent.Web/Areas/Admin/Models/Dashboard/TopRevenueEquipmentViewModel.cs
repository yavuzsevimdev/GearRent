namespace GearRent.Web.Areas.Admin.Models.Dashboard
{
    public class TopRevenueEquipmentViewModel
    {
        public string EquipmentId { get; set; } = string.Empty;

        public string EquipmentName { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public int ApprovedRentalCount { get; set; }

        public decimal ApprovedRentalValue { get; set; }
    }
}

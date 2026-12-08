namespace GearRent.Web.Areas.Admin.Models.Dashboard
{
    public class EquipmentRentalPerformanceViewModel
    {
        public string EquipmentId { get; set; } = string.Empty;

        public string EquipmentName { get; set; } = string.Empty;

        public int RentalCount { get; set; }

        public int TotalRentalDays { get; set; }
    }
}

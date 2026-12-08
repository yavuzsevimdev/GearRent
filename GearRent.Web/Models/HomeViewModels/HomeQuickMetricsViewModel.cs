namespace GearRent.Web.Models.HomeViewModels
{
    public class HomeQuickMetricsViewModel
    {
        public int TotalFleetUnits { get; set; }

        public int TotalCategories { get; set; }

        public int TotalEquipmentModels { get; set; }

        public decimal AverageDailyRate { get; set; }
    }
}

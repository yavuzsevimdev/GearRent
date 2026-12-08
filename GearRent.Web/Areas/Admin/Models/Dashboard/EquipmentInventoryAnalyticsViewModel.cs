namespace GearRent.Web.Areas.Admin.Models.Dashboard
{
    public class EquipmentInventoryAnalyticsViewModel
    {
        // Equipment Utilization
        public decimal UtilizationRate { get; set; }
        public decimal TargetUtilizationRate { get; set; } = 74m;

        public int TotalEquipment { get; set; }
        public int TotalStockQuantity { get; set; }
        public int LowStockCount { get; set; }
        public int OutOfStockCount { get; set; }

        // Category Distribution
        public List<CategoryEquipmentDistributionViewModel> CategoryDistribution { get; set; } = new();

        // Most & Least Rented
        public List<EquipmentRentalPerformanceViewModel> MostRentedEquipment { get; set; } = new();
        public List<EquipmentRentalPerformanceViewModel> LeastRentedEquipment { get; set; } = new();

        // Stock Alerts
        public List<EquipmentStockAlertViewModel> StockAlerts { get; set; } = new();

        public string Grouping { get; set; } = "weekly";
    }
}

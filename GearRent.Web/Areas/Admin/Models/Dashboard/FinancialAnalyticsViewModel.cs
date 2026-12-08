namespace GearRent.Web.Areas.Admin.Models.Dashboard
{
    public class FinancialAnalyticsViewModel
    { // Financial KPI Cards
        public decimal TotalApprovedRentalValue { get; set; }
        public decimal AverageRentalRequestValue { get; set; }

        public decimal HighestValueRentalRequest { get; set; }
        public string? HighestValueRentalRequestId { get; set; }
        public int HighestValueRentalDuration { get; set; }

        public decimal CompletedRentalValue { get; set; }
        public int CompletedRentalCount { get; set; }

        // Financial Charts
        public List<FinancialTrendItemViewModel> TrendData { get; set; } = new();

        public List<CategoryRentalValueViewModel> CategoryValues { get; set; } = new();

        public List<TopRevenueEquipmentViewModel> TopEquipment { get; set; } = new();

        public string Grouping { get; set; } = "weekly";
    }
}

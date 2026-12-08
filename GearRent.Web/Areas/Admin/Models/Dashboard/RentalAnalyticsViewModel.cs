namespace GearRent.Web.Areas.Admin.Models.Dashboard
{
    public class RentalAnalyticsViewModel
    { 
        // Genel bilgiler
        public int TotalRequests { get; set; }

        // Durum dağılımı
        public int ApprovedCount { get; set; }
        public int CompletedCount { get; set; }
        public int PendingCount { get; set; }
        public int RejectedCount { get; set; }
        public int CancelledCount { get; set; }

        public string Grouping { get; set; } = "weekly";

        // Grafik verileri
        public List<RentalTrendItemViewModel> TrendData { get; set; } = new();
    }
}

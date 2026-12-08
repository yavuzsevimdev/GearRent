namespace GearRent.Web.Areas.Admin.Models.Dashboard
{
    public class RentalTrendItemViewModel
    {
        // Grafikte gösterilecek tarih etiketi
        public string Label { get; set; }

        // Mevcut dönem
        public int TotalRequests { get; set; }
        public int ApprovedCount { get; set; }
        public int PendingCount { get; set; }
        public int RejectedCount { get; set; }
        public int CancelledCount { get; set; }
        public int CompletedCount { get; set; }

        // Önceki dönem
        public int PreviousPeriodRequests { get; set; }
    }
}

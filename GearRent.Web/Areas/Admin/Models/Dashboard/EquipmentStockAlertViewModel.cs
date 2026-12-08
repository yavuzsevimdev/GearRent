namespace GearRent.Web.Areas.Admin.Models.Dashboard
{
    public class EquipmentStockAlertViewModel
    {
        public string EquipmentId { get; set; } = string.Empty;

        public string EquipmentName { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }

        public int TotalStock { get; set; }

        public int AvailableStock { get; set; }

        public string StockStatus { get; set; } = string.Empty;
    }
}

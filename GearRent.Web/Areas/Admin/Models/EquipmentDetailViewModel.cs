namespace GearRent.Web.Areas.Admin.Models
{
    public class EquipmentDetailViewModel
    {// Equipment Information
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string CategoryName { get; set; }
        public decimal DailyPrice { get; set; }
        public int StockQuantity { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

        // Images
        public List<string> Images { get; set; } = new();

        // Technical Specifications
        public Dictionary<string, string> Specifications { get; set; } = new();

        // Fleet Inventory
        public int CurrentlyAvailable { get; set; }
        public int ActiveCustomerLeases { get; set; }
        public decimal AvailabilityRatio { get; set; }
    }
}

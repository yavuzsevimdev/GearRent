namespace GearRent.Web.DTOs.Equipment
{
    public class EquipmentListDto
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string CategoryId { get; set; }

        public string CategoryName { get; set; }

        public decimal DailyPrice { get; set; }

        public int StockQuantity { get; set; }

        public List<string> Images { get; set; } = new();

        public string ImageUrl => Images?.FirstOrDefault() ?? string.Empty;

        public Dictionary<string, string> Specifications { get; set; } = new();

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}

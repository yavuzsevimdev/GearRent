namespace GearRent.Web.Models.EquipmentViewModels
{
    public class EquipmentListViewModel
    {
        public string Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string CategoryName { get; set; }

        public decimal DailyPrice { get; set; }

        public int StockQuantity { get; set; }

        public string ImageUrl { get; set; }

        public Dictionary<string, string> Specifications { get; set; } = new();
    }
}

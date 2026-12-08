namespace GearRent.Web.Areas.Admin.Models.Dashboard
{
    public class CategoryEquipmentDistributionViewModel
    {
        public string CategoryId { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;

        public int EquipmentCount { get; set; }

        public decimal Percentage { get; set; }
    }
}

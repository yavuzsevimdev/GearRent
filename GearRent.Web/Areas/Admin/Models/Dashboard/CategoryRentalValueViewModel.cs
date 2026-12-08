namespace GearRent.Web.Areas.Admin.Models.Dashboard
{
    public class CategoryRentalValueViewModel
    {
        public string CategoryId { get; set; } = string.Empty;

        public string CategoryName { get; set; } = string.Empty;

        public decimal ApprovedRentalValue { get; set; }

        public decimal Percentage { get; set; }
    }
}

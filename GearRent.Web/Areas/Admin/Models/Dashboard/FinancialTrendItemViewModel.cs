namespace GearRent.Web.Areas.Admin.Models.Dashboard
{
    public class FinancialTrendItemViewModel
    {
        public string Label { get; set; } = string.Empty;

        public decimal ApprovedRentalValue { get; set; }

        public decimal PreviousPeriodValue { get; set; }
    }
}

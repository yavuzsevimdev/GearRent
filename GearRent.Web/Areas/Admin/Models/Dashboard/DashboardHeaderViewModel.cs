namespace GearRent.Web.Areas.Admin.Models.Dashboard
{
    public class DashboardHeaderViewModel
    {
        public DateTime CurrentDate { get; set; } = DateTime.Today;

        public string SelectedRange { get; set; } = "7d";

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }
    }
}

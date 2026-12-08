namespace GearRent.Web.Areas.Admin.Models.Dashboard
{
    public class DashboardFilterViewModel
    {
        public string Range { get; set; } = "7d";

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }
    }
}

namespace GearRent.Web.Areas.Admin.Models.Dashboard
{
    public class CustomerAnalyticsViewModel
    {// Customer Statistics
        public int TotalCustomers { get; set; }
        public int NewCustomers { get; set; }
        public int ReturningCustomers { get; set; }
        public decimal AverageRequestsPerCustomer { get; set; }

        // Customer Growth Chart
        public List<CustomerGrowthItemViewModel> GrowthData { get; set; } = new();

        // Top Customers
        public List<TopCustomerViewModel> TopCustomers { get; set; } = new();

        public string Grouping { get; set; } = "weekly";
    }
}

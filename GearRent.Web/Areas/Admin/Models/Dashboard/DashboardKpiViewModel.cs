namespace GearRent.Web.Areas.Admin.Models.Dashboard
{
    public class DashboardKpiViewModel
    { 
        // Equipment
        public int TotalEquipment { get; set; }
        public int ActiveEquipment { get; set; }
        public int PassiveEquipment { get; set; }

        // Rental Requests
        public int TotalRentalRequests { get; set; }
        public int PreviousPeriodRentalRequests { get; set; }

        // Customers
        public int TotalCustomers { get; set; }
        public int NewCustomers { get; set; }

        // Approved Rental Value
        public decimal ApprovedRentalValue { get; set; }
        public decimal PreviousPeriodApprovedRentalValue { get; set; }

        // Pending Approvals
        public int PendingApprovals { get; set; }

        public decimal RentalRequestsChangePercentage { get; set; }
        public decimal ApprovedRentalValueChangePercentage { get; set; }
    }
}

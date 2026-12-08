using GearRent.Web.Areas.Admin.Models.Dashboard;

namespace GearRent.Web.Services.Abstract
{
    public interface IDashboardService
    {
        Task<DashboardKpiViewModel> GetKpiCardsAsync(DashboardFilterViewModel filter);
        Task<RentalAnalyticsViewModel> GetRentalAnalyticsAsync(DashboardFilterViewModel filter, string grouping = "weekly");
        Task<FinancialAnalyticsViewModel> GetFinancialAnalyticsAsync(DashboardFilterViewModel filter, string grouping = "weekly");
        Task<EquipmentInventoryAnalyticsViewModel> GetEquipmentInventoryAnalyticsAsync(DashboardFilterViewModel filter, string grouping = "weekly");
        Task<CustomerAnalyticsViewModel> GetCustomerAnalyticsAsync(DashboardFilterViewModel filter, string grouping = "weekly");
        Task<OperationalActivityViewModel> GetOperationalActivityAsync();
    }
}

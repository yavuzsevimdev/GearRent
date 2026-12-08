namespace GearRent.Web.Models.EquipmentViewModels
{
    public class EquipmentFilterViewModel
    {
        // Search
        public string? Search { get; set; }

        // Category Filter
        public string? CategoryId { get; set; }

        public List<EquipmentCategoryFilterViewModel> Categories { get; set; } = new();

        // Price Filter
        public decimal? MinPrice { get; set; }

        public decimal? MaxPrice { get; set; }

        public decimal AvailableMinPrice { get; set; }

        public decimal AvailableMaxPrice { get; set; }

        // Availability Filter
        public bool InStockOnly { get; set; }

        // Rental Date Filter
        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        // Sorting
        public string SortBy { get; set; } = "newest";

        // Equipment List
        public List<EquipmentListViewModel> Equipments { get; set; } = new();

        // Pagination
        public int CurrentPage { get; set; } = 1;

        public int PageSize { get; set; } = 9;

        public int TotalCount { get; set; }

        public int TotalPages =>
            (int)Math.Ceiling((double)TotalCount / PageSize);
    }
}

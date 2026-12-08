namespace GearRent.Web.DTOs.Equipment
{
    public class EquipmentFilterDto
    {
        public string? Search { get; set; }

        public string? CategoryId { get; set; }

        public decimal? MinPrice { get; set; }

        public decimal? MaxPrice { get; set; }

        public bool InStockOnly { get; set; }

        public string SortBy { get; set; } = "newest";

        // Rental Date Filter
        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public int Page { get; set; } = 1;

        public int PageSize { get; set; } = 9;
    }
}
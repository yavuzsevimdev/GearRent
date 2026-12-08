using GearRent.Web.Entities;

namespace GearRent.Web.DTOs.Rental
{
    public class AdminRentalDto
    {
        public string RentalId { get; set; }

        public string EquipmentId { get; set; }

        public string EquipmentName { get; set; }

        public string? EquipmentImage { get; set; }

        public string UserId { get; set; }

        public string CustomerName { get; set; }

        public string CustomerEmail { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int Quantity { get; set; }

        public decimal DailyPrice { get; set; }

        public decimal TotalPrice { get; set; }

        public RentalStatus Status { get; set; }

        public DateTime RequestDate { get; set; }

        public string? AdminNote { get; set; }

        public int StockQuantity { get; set; }     
        public int AvailableForPeriod { get; set; }  


    }
}

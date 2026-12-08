namespace GearRent.Web.DTOs.Rental
{
    public class RentalListDto
    {
        public string Id { get; set; }

        public string EquipmentId { get; set; }

        public string EquipmentName { get; set; }

        public string EquipmentImageUrl { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int Quantity { get; set; }

        public decimal DailyPrice { get; set; }

        public int TotalDays { get; set; }

        public decimal TotalPrice { get; set; }

        public string Status { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace GearRent.Web.DTOs.Rental
{
    public class CreateRentalDto
    {
        [Required]
        public string EquipmentId { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Range(1, 1000)]
        public int Quantity { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace GearRent.Web.DTOs.Rental
{
    public class UpdateRentalStatusDto
    {
        [Required]
        public string RentalId { get; set; }

        [Required]
        public string Status { get; set; }
    }
}

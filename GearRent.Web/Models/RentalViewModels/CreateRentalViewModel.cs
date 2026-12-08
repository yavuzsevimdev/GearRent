using System.ComponentModel.DataAnnotations;

namespace GearRent.Web.Models.RentalViewModels
{
    public class CreateRentalViewModel
    {
        [Required]
        public string EquipmentId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; } = 1;
    }
}

using System.ComponentModel.DataAnnotations;

namespace GearRent.Web.DTOs.Equipment
{
    public class CreateEquipmentDto
    {
        [Required(ErrorMessage = "Ekipman adı zorunludur.")]
        [StringLength(150)]
        public string Name { get; set; }

        [Required]
        [StringLength(2000)]
        public string Description { get; set; }

        [Required]
        public string CategoryId { get; set; }

        [Range(0.01, 100000000)]
        public decimal DailyPrice { get; set; }

        [Range(0, 100000)]
        public int StockQuantity { get; set; }

        public List<string> Images { get; set; } = new List<string>();

        public Dictionary<string, string> Specifications { get; set; } = new();

        public bool IsActive { get; set; } = true;
    }
}

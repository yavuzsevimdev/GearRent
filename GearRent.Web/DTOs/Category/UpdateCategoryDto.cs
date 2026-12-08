using System.ComponentModel.DataAnnotations;

namespace GearRent.Web.DTOs.Category
{
    public class UpdateCategoryDto
    {
        [Required]
        public string Id { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public string ImageUrl { get; set; }

        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }

    }
}

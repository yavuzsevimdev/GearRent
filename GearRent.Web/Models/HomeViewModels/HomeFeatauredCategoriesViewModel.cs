namespace GearRent.Web.Models.HomeViewModels
{
    public class HomeFeatauredCategoriesViewModel
    {
        public string CategoryId { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string ImageUrl { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedDate { get; set; }
        public int EquipmentCount { get; set; }
    }
}

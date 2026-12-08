using AutoMapper;
using GearRent.Web.DTOs.Category;
using GearRent.Web.DTOs.Equipment;
using GearRent.Web.DTOs.Rental;
using GearRent.Web.Entities;

namespace GearRent.Web.Mapping
{
    public class GeneralMapping : Profile
    {
        public GeneralMapping()
        {
            // CATEGORY MAPPINGS
            CreateMap<Category, CategoryListDto>();

            CreateMap<CreateCategoryDto, Category>();

            CreateMap<UpdateCategoryDto, Category>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore()).ReverseMap();
            CreateMap<CategoryListDto, UpdateCategoryDto>().ReverseMap();


            // EQUIPMENT MAPPINGS
            CreateMap<Equipment, EquipmentListDto>()
                .ForMember(
                    dest => dest.CategoryName,
                    opt => opt.Ignore())
                .ForMember(
                    dest => dest.ImageUrl,
                    opt => opt.MapFrom(src => src.Images.FirstOrDefault()));

            CreateMap<CreateEquipmentDto, Equipment>();

            CreateMap<UpdateEquipmentDto, Equipment>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedDate, opt => opt.Ignore());


            // RENTAL MAPPINGS
            CreateMap<CreateRentalDto, Rental>();

            CreateMap<Rental, RentalListDto>()
                .ForMember(
                    dest => dest.EquipmentName,
                    opt => opt.Ignore())
                .ForMember(
                    dest => dest.EquipmentImageUrl,
                    opt => opt.Ignore());
        }
    }
}

using AutoMapper;
using Microsoft.EntityFrameworkCore.Internal;
using project.DTO.WishListDTO;
using project.DTOS.CategoryDTO;
using project.Models;

namespace project.MapperConfiguration
{
    public class WishlistMapConfig : Profile
    {
        public WishlistMapConfig()
        {
            // Mapping from Wishlist to WishlistDto and reverse
            CreateMap<wishlist, WishlistDto>()
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Wishlisttems))
                .ReverseMap() // Automatically creates the reverse mapping
                .ForMember(dest => dest.wishlistID, opt => opt.Ignore()); // Ignore WishlistID during reverse mapping

            // Mapping from Wishlisttem to WishlistItemDto and reverse
            CreateMap<Wishlisttem, WishlistItemDto>()
                .ReverseMap() // Automatically creates the reverse mapping
                .ForMember(dest => dest.WishlistItemID, opt => opt.Ignore()); // Ignore WishlistItemID during reverse mapping


            // Mapper For CategoriesDTO
            CreateMap<Category, CategoryDetailsDTO>()

                .ForMember(dest => dest.ParentCategoryId, option => option.MapFrom(src => src.CategoryID))
                .ForMember(dest => dest.ParentCategoryName, option => option.MapFrom(src => src.CategoryName))
                .ForMember(dest => dest.SubCategoryDetails, option => option.MapFrom(src => src.SubCategories))

                .ReverseMap();

            CreateMap<SubCategoryDetailsDTO, SubCategory>()
                .ForMember(dest => dest.sub_categoryID, option => option.MapFrom(src => src.SubCategoryId))
                .ForMember(dest => dest.title, option => option.MapFrom(src => src.SubCategoryName))
                //.ForMember(dest=>dest.Category,option=>option.Ignore())
                .ReverseMap();

            //CreateMap<SubCategory, SubCategoryDetailsDTO>()
            //    .ForMember(dest => dest.SubCategoryId, option => option.MapFrom(src => src.sub_categoryID))
            //    .ForMember(dest => dest.SubCategoryName, option => option.MapFrom(src => src.title))
            //    .ReverseMap();

        }
    }
}
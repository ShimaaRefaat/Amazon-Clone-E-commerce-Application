using AutoMapper;
using project.DTO.CartDTOs;
using project.DTO.CategoryDTO;
using project.DTO.ReviewDTOs;
using project.Models;

namespace project.MapperConfiguration
{
    public class CategoryMapConfig : Profile
    {
        public CategoryMapConfig() {
            CreateMap<Category, AddCategoryDto>().ReverseMap();
            CreateMap<Category,UpdateCategoryDTO>().ReverseMap();
            CreateMap<Cart, CartDto>()
                 .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.CartItems));

            // Reverse mapping from CartDto to Cart (ignore CartID)
            CreateMap<CartDto, Cart>()
                .ForMember(dest => dest.CartID, opt => opt.Ignore()) // Ignore CartID
                .ForMember(dest => dest.CartItems, opt => opt.MapFrom(src => src.Items));

            // Mapping from CartItem to CartItemDto (exclude ImgCover)
            CreateMap<CartItem, CartItemDto>();

            // Reverse mapping from CartItemDto to CartItem (ignore CartItemID)
            CreateMap<CartItemDto, CartItem>()
                .ForMember(dest => dest.CartItemID, opt => opt.Ignore()); // Ignore CartItemID


        }
    }
}

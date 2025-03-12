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

            CreateMap<CartItem, CartItemDto>();

            CreateMap<CartItem, CartItemDto>().ReverseMap();
            CreateMap<Review, ReviewDTO>().ReverseMap();

        }
    }
}

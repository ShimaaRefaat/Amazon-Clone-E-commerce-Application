using AutoMapper;
using project.DTO.CartDTOs;
using project.DTO.CategoryDTO;
using project.DTO.ProductDTOs;
using project.DTO.ReviewsDTO;
using project.DTOS.CategoryDTO;
using project.DTOS.ProductAttribute;
using project.DTOS.ProductDTOs;
using project.DTOS.ReviewsDTOS;
using project.DTOS.RoleDTOS;
using project.DTOS.SubCategoryDTOS;
using project.DTOS.UserDTOS;
using project.Models;


namespace project.MapperConfiguration
{
    public class MapConfig : Profile
    {
        public MapConfig() {
            CreateMap<Category, AddCategoryDto>().ReverseMap();
            CreateMap<Category, UpdateCategoryDTO>().ReverseMap();
            CreateMap<Category,ReadCategoryDTO>().ReverseMap(); 



            CreateMap<Product, ReadProductDTO>().ReverseMap();
            CreateMap<Product, AddProductDTO>().AfterMap((src,dest)=>{ src.ApplicationUser.NormalizedUserName = dest.SellerName;
            src.sub_category.title = dest.SubCategoryName;
            }).ReverseMap();
            CreateMap<Product, UpdateProductDTO>().AfterMap((src, dest) => { src.ApplicationUser.NormalizedUserName = dest.SellerName; }).ReverseMap();


            CreateMap<ProductImage, ReadProductImageDTO>().ReverseMap();


            CreateMap<Review, ReadReviewsDTO>()
     .AfterMap((src, dest) =>
     {
         dest.UserName = src.ApplicationUser.UserName; 
     })
     .ReverseMap();



            CreateMap<product_Attribute, ReadProductAttributeDTO>().ReverseMap();
            CreateMap<ApplicationUser, ReadUserDTO>().AfterMap((src,dest)=> { dest.Id = src.Id; });
            


            CreateMap<SubCategory, AddSubCategoryDTO>();
            CreateMap<AddSubCategoryDTO, SubCategory>();
            CreateMap<SubCategory, readSubcategoryDto>().AfterMap((src, dest) => { dest.CategoryName = src.Category.CategoryName; }).ReverseMap();

            CreateMap<SubCategory, UpdateSubCategoryDTO>().ReverseMap();

            CreateMap<Cart, CartDto>()
                 .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.CartItems));

           
            CreateMap<CartDto, Cart>()
                .ForMember(dest => dest.CartID, opt => opt.Ignore()) 
                .ForMember(dest => dest.CartItems, opt => opt.MapFrom(src => src.Items));

       
            CreateMap<CartItem, CartItemDto>();

       
            CreateMap<CartItemDto, CartItem>()
                .ForMember(dest => dest.CartItemID, opt => opt.Ignore());

            CreateMap<Deal, dealsDTO>();
            CreateMap<Product, ReadProductDTO>()
                .ForMember(dest => dest.Deal, opt => opt.MapFrom(src => src.Deal));



        }
    }
}

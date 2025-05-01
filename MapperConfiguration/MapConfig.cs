using AutoMapper;
using project.DTO.CartDTOs;
using project.DTO.CategoryDTO;
using project.DTO.ProductDTOs;
using project.DTO.ReviewsDTO;
using project.DTOS.CategoryDTO;
using project.DTOS.DeliveryDTO;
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
        public MapConfig()
        {
            CreateMap<Category, AddCategoryDto>().ReverseMap();
            CreateMap<Category, UpdateCategoryDTO>().ReverseMap();
            CreateMap<Category, ReadCategoryDTO>().ReverseMap();

         CreateMap<DeliveryOrderTrack,DeliveryTrackDTO>().ReverseMap();  



      //CreateMap<Product, ReadProductDTO>()
      //    .ForMember(dest=>dest.ProductID,option=>option.MapFrom(src=>src.ProductID))
      //    .ForMember(dest=>dest.Deal, option=>option.MapFrom(src=>src.Deal))
      //    .ForMember(dest => dest.Reviews, opt => opt.MapFrom(src => src.Reviews != null ? src.Reviews : null))
      //    .ReverseMap();


      //CreateMap<Product, ReadProductDTO>()



      CreateMap<Product, ReadProductDTO>().ReverseMap();
            CreateMap<Product, AddProductDTO>().AfterMap((src,dest) => {
                dest.ProductImages = src.ProductImages.Select(x =>
            {
                return new ReadProductImageDTO
                {
                    ImageID = x.ImageID,
                    ImageURL = x.ImageURL,

                };
            }).ToList();
            }).ReverseMap();





            //CreateMap<AddProductDTO, Product>().AfterMap((src, dest) => src.SubCategoryName = dest.sub_category.title);
            CreateMap<Product, UpdateProductDTO>().ReverseMap();


            CreateMap<ProductImage, ReadProductImageDTO>().ReverseMap();


            CreateMap<Review, ReadReviewsDTO>()
     .AfterMap((src, dest) =>
     {
         //dest.UserName = src.ApplicationUser.UserName;
     })
     .ReverseMap();



            CreateMap<product_Attribute, ReadProductAttributeDTO>().ReverseMap();
            CreateMap<ApplicationUser, ReadUserDTO>().AfterMap((src, dest) => { dest.Id = src.Id; });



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


            CreateMap<CartItem, CartItemDto>()
    .ForMember(dest => dest.DiscountPercentage, opt => opt.MapFrom(src =>
        src.Product.Deal != null &&
        src.Product.Deal.StartDate <= DateTime.Now &&
        src.Product.Deal.EndDate >= DateTime.Now
            ? src.Product.Deal.DiscountPercentage
            : 0))

    .ForMember(dest => dest.PriceAfterDiscount, opt => opt.MapFrom(src =>
        src.Product.Deal != null &&
        src.Product.Deal.StartDate <= DateTime.Now &&
        src.Product.Deal.EndDate >= DateTime.Now
            ? src.Product.Price - (src.Product.Price * src.Product.Deal.DiscountPercentage / 100)
            : src.Product.Price))

    .ForMember(dest => dest.TotalAfterDiscount, opt => opt.MapFrom(src =>
        src.Product.Deal != null &&
        src.Product.Deal.StartDate <= DateTime.Now &&
        src.Product.Deal.EndDate >= DateTime.Now
            ? (src.Product.Price - (src.Product.Price * src.Product.Deal.DiscountPercentage / 100)) * src.Quantity
            : src.Product.Price * src.Quantity));


            CreateMap<Deal, dealsDTO>();
            CreateMap<Product, ReadProductDTO>()
                .ForMember(dest => dest.Deal, opt => opt.MapFrom(src => src.Deal));



        }
    }
}

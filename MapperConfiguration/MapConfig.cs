using AutoMapper;
using project.DTO.CategoryDTO;
using project.DTO.ProductDTOs;
using project.DTO.ReviewsDTO;
using project.DTOS.ProductAttribute;
using project.DTOS.ProductDTOs;
using project.DTOS.ReviewsDTOS;
using project.DTOS.SubCategoryDTOS;
using project.Models;

namespace project.MapperConfiguration
{
    public class MapConfig : Profile
    {
        public MapConfig() {
            CreateMap<Category, AddCategoryDto>().ReverseMap();
            CreateMap<Category, UpdateCategoryDTO>().ReverseMap();



            CreateMap<Product, ReadProductDTO>().ReverseMap();
            CreateMap<Product, AddProductDTO>().AfterMap((src,dest)=>{ src.ApplicationUser.NormalizedUserName = dest.SellerName;
            src.sub_category.title = dest.SubCategoryName;
            }).ReverseMap();
            CreateMap<Product, UpdateProductDTO>().AfterMap((src, dest) => { src.ApplicationUser.NormalizedUserName = dest.SellerName; }).ReverseMap();


            CreateMap<ProductImage, ReadProductImageDTO>().ReverseMap();


            CreateMap<Review, ReadReviewsDTO>().AfterMap((src, dest) =>
            {
                dest.CustomerNAme = src.ApplicationUser.Name; }).ReverseMap();


            CreateMap<product_Attribute, ReadProductAttributeDTO>().ReverseMap();

         

            CreateMap<SubCategory, AddSubCategoryDTO>().AfterMap((src,dest) => { src.Category.CategoryName = dest.categoryName; }).ReverseMap();
            CreateMap<SubCategory, UpdateSubCategoryDTO>().ReverseMap();




        }
    }
}

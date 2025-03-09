using AutoMapper;
using project.DTO.CategoryDTO;
using project.Models;

namespace project.MapperConfiguration
{
    public class CategoryMapConfig : Profile
    {
        public CategoryMapConfig() {
            CreateMap<Category, AddCategoryDto>().ReverseMap();
            CreateMap<Category,UpdateCategoryDTO>().ReverseMap();   
        }
    }
}

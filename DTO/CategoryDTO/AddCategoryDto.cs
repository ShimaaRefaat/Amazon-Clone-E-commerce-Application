using System.ComponentModel.DataAnnotations;

namespace project.DTO.CategoryDTO
{
    public class AddCategoryDto
    {
        public int CategoryID { get; set; }

      
        public string CategoryName { get; set; }

     
        public string CategoryImg { get; set; }

        public string Description { get; set; }

    }
}

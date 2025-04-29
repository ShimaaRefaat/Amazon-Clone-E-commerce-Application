namespace project.DTOS.CategoryDTO
{
    public class CategoryDetailsDTO
    {
        // Parent 
        public int ParentCategoryId { get; set; }
        public string ParentCategoryName { get; set; }
        public List<SubCategoryDetailsDTO> SubCategoryDetails { get; set; } = new List<SubCategoryDetailsDTO> { };
    }
    public class SubCategoryDetailsDTO
    {
        // Child
        public int SubCategoryId { get; set; }
        public string SubCategoryName { get; set; }
        //public int ParentCategoryId { get; set; }
    }
}

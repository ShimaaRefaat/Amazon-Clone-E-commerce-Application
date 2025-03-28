using Microsoft.AspNetCore.Mvc;
using project.DTO.ProductDTOs;
using project.Models;

namespace project.Interfaces
{
    public interface IProductRepository : IGenericRepository<Product>   
    {
      

        public Task<List<Product>> GetProductsBasedOnPrice(int price);
         public  Task<List<Product>> GetByNamedAsync(string name);
        public Task<List<Product>> GetBySubCategoryAsync(string subCategory);



    }
}

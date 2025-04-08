using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project.DTO.ProductDTOs;
using project.Interfaces;
using project.Models;

namespace project.Repository
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        
        public ProductRepository(AmazonCloneDBContext _amazon):base(_amazon)
        {
     
        }
        [HttpGet("GetProductsBasedOnPrice/{price}")]
        public async Task<List<Product>> GetProductsBasedOnPrice(int price)
        {
            List<Product> products = await amazon.Products.Where(x => x.Price <= price).ToListAsync();  
            return products;
        }

        public async Task<List<Product>> GetByNamedAsync(string name)
        {
            List<Product> products = await amazon.Products.Where(x => x.Name.Contains(name)).ToListAsync();
            return products;
        }


        public async Task<List<Product>> GetBySubCategoryAsync(string subcategory)
        {
            List<Product> products = await amazon.Products.Where(x => x.sub_category.title.Contains(subcategory)).ToListAsync();
            return products;
        }

        public async Task<List<Product>> GetByCategoryAsync(string category)
        {
            List<Product> products = await amazon.Products.Where(x => x.Category.CategoryName.Contains(category)).ToListAsync();
            return products;
        }
    }
}

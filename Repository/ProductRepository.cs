using AutoMapper;
using FuzzySharp;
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
        public async Task<Product> GetProductWithImagesAsync(int id)
        {
            return await amazon.Products
                .Include(p => p.ProductImages)
                .FirstOrDefaultAsync(p => p.ProductID == id);
        }

        public async Task<IEnumerable<Product>> GetProductsByFuzzyMatch(string term)
        {
            if (string.IsNullOrWhiteSpace(term))
                return Enumerable.Empty<Product>();

            var allProducts = await amazon.Products
                .Include(p => p.Category)
                .Include(p => p.sub_category)
                .ToListAsync();

            term = term.ToLower().Trim();
            var terms = term.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            var matchedProducts = allProducts
                .Select(p =>
                {
                    var name = p.Name?.ToLower() ?? "";
                    var category = p.Category?.CategoryName?.ToLower() ?? "";
                    var description = p.Descreption?.ToLower() ?? "";
                    var tags = p.sub_category != null ? new List<string> { p.sub_category.title.ToLower() } : new List<string>();

                    var exactMatch = name.Equals(term) ||
                                     tags.Contains(term) ||
                                     name.Contains(term);

                    var nameScore = Fuzz.PartialRatio(name, term) * 0.6;
                    var tagScore = tags.Any() ? Fuzz.PartialRatio(string.Join(" ", tags), term) * 0.3 : 0;
                    var categoryScore = Fuzz.PartialRatio(category, term) * 0.1;

                    var fullTextScore = Math.Max(
                        Math.Max(Fuzz.Ratio(name, term), Fuzz.PartialRatio(name, term)),
                        Math.Max(Fuzz.TokenSetRatio(name, term), Fuzz.TokenSortRatio(name, term))
                    );

                    return new
                    {
                        Product = p,
                        IsExactMatch = exactMatch,
                        WeightedScore = nameScore + tagScore + categoryScore,
                        FullTextScore = fullTextScore
                    };
                })
                .Where(p => p.IsExactMatch || p.WeightedScore >= 65 || p.FullTextScore >= 70)
                .OrderByDescending(p => p.IsExactMatch)
                .ThenByDescending(p => p.WeightedScore)
                .ThenByDescending(p => p.FullTextScore)
                .Select(p => p.Product);

            return matchedProducts;
        }
    }
}

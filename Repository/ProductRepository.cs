using AutoMapper;
using FuzzySharp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project.DTO.ProductDTOs;
using project.DTOS.ProductDTOs;
using project.Interfaces;
using project.Models;
using project.DTOS.OrderItemsDto;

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
            List<Product> products = await amazon.Products.Where(x => x.Name.Contains(name)).Include(x => x.Deal).ToListAsync();
            return products;
        }


        public async Task<List<Product>> GetBySubCategoryAsync(string subcategory)
        {
            List<Product> products = await amazon.Products.Where(x => x.sub_category.title.Contains(subcategory)).Include(x => x.Deal).ToListAsync();
            return products;
        }

        public async Task<List<Product>> GetByCategoryAsync(string category)
        {
            List<Product> products = await amazon.Products.Where(x => x.Category.CategoryName.Contains(category)).Include(x => x.Deal).ToListAsync();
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
                    var tag = p.sub_category?.title?.ToLower() ?? "";

                    var combinedText = $"{name} {category} {description} {tag}";

                    // تقييم كل كلمة مدخلة على اسم المنتج والتاج
                    var nameScore = terms.Select(t => Fuzz.PartialRatio(name, t)).Max();
                    var tagScore = terms.Select(t => Fuzz.PartialRatio(tag, t)).Max();
                    var categoryScore = terms.Select(t => Fuzz.PartialRatio(category, t)).Max();
                    var descriptionScore = terms.Select(t => Fuzz.PartialRatio(description, t)).Max();

                    // وزن أعلى للاسم والتاج
                    var weightedScore =
                        nameScore * 0.6 +
                        tagScore * 0.3 +
                        categoryScore * 0.05 +
                        descriptionScore * 0.05;

                    // تطابق كامل أو شبه كامل
                    var fullTextScore = Fuzz.TokenSetRatio(combinedText, term);

                    // نعتبره مطابق لو واحد فيهم قوي
                    bool isStrongMatch =
                        nameScore >= 80 ||
                        tagScore >= 80 ||
                        fullTextScore >= 80;

                    return new
                    {
                        Product = p,
                        WeightedScore = weightedScore,
                        FullTextScore = fullTextScore,
                        IsStrongMatch = isStrongMatch
                    };
                })
                .Where(p => p.WeightedScore >= 60 || p.IsStrongMatch)
                .OrderByDescending(p => p.IsStrongMatch)
                .ThenByDescending(p => p.WeightedScore)
                .ThenByDescending(p => p.FullTextScore)
                .Select(p => p.Product)
                .ToList();

            return matchedProducts;
        }



        public async Task<List<Product>> GetAllPaginatedProducts()
        {
            var products = await amazon.Products
                //.Include(sc=>sc.sub_category)
                //.ThenInclude(pc=>pc.Category)
                //.Include(c=>c.Category)
                //.ThenInclude(sc=>sc.SubCategories)
                .ToListAsync();
            return products;
        }
        public async Task<List<BestSellerProductDto>> GetBestSellingProductsAsync(int top)
        {
            var bestSellers = await amazon.OrderItems
                .Where(oi => oi.ProductID.HasValue)
                .Include(oi => oi.Product)
                .GroupBy(oi => oi.ProductID)
                .Select(g => new BestSellerProductDto
                {
                    ProductID = g.Key.Value,
                    ProductName = g.First().Product.Name,
                    ProductImageUrl = g.First().Product.ImgCover,
                    TotalQuantitySold = g.Sum(x => x.Quantity ?? 0)
                })
                .OrderByDescending(p => p.TotalQuantitySold)
                .Take(top)
                .ToListAsync();

            return bestSellers;
        }

       

    }
}

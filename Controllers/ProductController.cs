using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using project.DTO.CategoryDTO;
using project.DTO.ProductDTOs;
using project.DTOS.ProductDTOs;
using project.Models;
using project.Repository;
using project.UnitOfWorks;
using System.Text;
using project.DTO.ReviewsDTO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;


namespace project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        UnitOfWork unit;
        IMapper mapper;
        ProductRepository repository;
        public ProductController(UnitOfWork _unit, IMapper _mapper, ProductRepository _repository)
        {
            unit = _unit;
            mapper = _mapper;
            repository = _repository;
        }
        [HttpGet("GetAllProducts")]
        public async Task<List<ReadProductDTO>> GetAllProducts()
        {
            var products = await unit.ProductRepository.GetAllAsync(x => x.ProductImages, x => x.Reviews, x => x.product_Attributes);
            var productDTOs = mapper.Map<List<ReadProductDTO>>(products).ToList();
            return (productDTOs);
        }

        [HttpGet("GetTotalPagesByCategory/{ParentId}/{ChildId}")]
        public async Task<int> GetTotalPagesByCategory(int ParentId , int ChildId)
        {
            var products = await repository.GetAllPaginatedProducts();
            var mappedResult = mapper.Map<List<ReadProductDTO>>(products);
            if (ParentId > 0)
                mappedResult = mappedResult.Where(pc => pc.CategoryID == ParentId).ToList();
            if (ChildId > 0)
                mappedResult = mappedResult.Where(pc => pc.sub_categoryID == ChildId).ToList();
            var totalCount = mappedResult.Count();
            var pgSize = 16;
            var totalPages = (int)Math.Ceiling((double)totalCount / pgSize);
            return totalPages;  
        }


        [HttpGet("GetAllProductsPagination/{ParentId}/{ChildId}/{pgNumber}/{pgSize}")]
        public async Task<IActionResult> GetAllProducts(int ParentId,int ChildId,int pgNumber, int pgSize)
        {
            var result = await repository.GetAllPaginatedProducts();
            var mappedResult = mapper.Map<List<ReadProductDTO>>(result);
            if (ParentId > 0)
                mappedResult = mappedResult.Where(pc => pc.CategoryID == ParentId).ToList();
            if (ChildId > 0)
                mappedResult = mappedResult.Where(pc => pc.sub_categoryID == ChildId).ToList();
            mappedResult = mappedResult.Skip((pgNumber - 1) * pgSize).Take(pgSize).ToList();
            return Ok(mappedResult);
        }
        [HttpGet("GetAllProductsDesc")]
        public async Task<IActionResult> GetAllProductsDesc()
        {
            var products = await GetAllProducts();
            var productDTOs = products.OrderByDescending(x => x.Price).ToList();
            return Ok(productDTOs);
        }
        [HttpGet("GetByName/{name}")]
        public async Task<IActionResult> GetByNAme(string name)
        {
            List<Product> products = await repository.GetByNamedAsync(name);
            if (products == null) return NotFound();
            List<ReadProductDTO> productDTO = mapper.Map<List<ReadProductDTO>>(products);
            return Ok(productDTO);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            Product product = await unit.ProductRepository.GetByIdAsync(id);
            if (product == null) return NotFound();
            ReadProductDTO productDTO = mapper.Map<ReadProductDTO>(product);
            return Ok(productDTO);
        }
        [HttpGet("GetBySubCategory/{subCategory}")]
        public async Task<IActionResult> GetBySubCategory(string subCategory)
        {
            List<Product> products = await repository.GetBySubCategoryAsync(subCategory);
            if (products == null) return NotFound();
            List<ReadProductDTO> productDTO = mapper.Map<List<ReadProductDTO>>(products);
            return Ok(productDTO);
        }
        [HttpGet("GetByCategory/{categoryName}")]
        public async Task<IActionResult> GetByCategory(string categoryName)
        {
            List<Product> products = await repository.GetByCategoryAsync(categoryName);
            if (products == null) return NotFound();
            List<ReadProductDTO> productDTO = mapper.Map<List<ReadProductDTO>>(products);
            return Ok(productDTO);
        }
        [HttpGet("GetProductBasedOnPrice/{price}")]
        public async Task<IActionResult> GetProductsBasedOnPrice(int price)
        {
            List<Product> products =   await unit.ProductRepository.GetProductsBasedOnPrice(price);     
            if (products == null) return NotFound();
            List<ReadProductDTO> productDTO = mapper.Map<List<ReadProductDTO>>(products);
            return Ok(productDTO);
        }
        [HttpGet("GetCategoriesAndSubCategories")]
        public IActionResult GetCategoriesAndSubCategories()
        {
            var categories = unit.AmazonContext.Categories
                                     .Select(c => new { c.CategoryID, c.CategoryName })
                                     .ToList();

            var subCategories = unit.AmazonContext.SubCategories
                                         .Select(sc => new { sc.sub_categoryID, sc.title, sc.CategoryID,sc.Category.CategoryName })
                                         .ToList();

            var result = new
            {
                Categories = categories,
                SubCategories = subCategories
            };

            return Ok(result);
        }





        [HttpPost]
        public async Task<IActionResult> AddProduct([FromBody] AddProductDTO productDto)
        {

            var category = unit.AmazonContext.Categories.FirstOrDefault(c => c.CategoryID == productDto.CategoryID);
            var subCategory = await unit.AmazonContext.SubCategories
     .FirstOrDefaultAsync(sc => sc.sub_categoryID == productDto.sub_categoryID
                              && sc.CategoryID == productDto.CategoryID);

            if (category == null )
            {
                return BadRequest("Invalid Category id");
            }
            if(subCategory == null)
                return BadRequest("unmatched or invalid");

            var product = new Product
            {
                Name = productDto.Name,
                Price = productDto.Price,
                PriceAfterDiscount = productDto.PriceAfterDiscount,
                Descreption = productDto.Descreption,
                StockQuantity = productDto.StockQuantity,
                Rating = productDto.Rating,
                ImgCover = productDto.ImgCover,
                CategoryID = productDto.CategoryID,
                sub_categoryID = productDto.sub_categoryID,
                ApplicationUserId=productDto.ApplicationUserId
            };

          await  unit.ProductRepository.AddAsync(product);
          await  unit.SaveAsync();
            foreach (var imgDto in productDto.ProductImages)
            {
                var image = new ProductImage
                {
                    ImageURL = imgDto.ImageURL,
                    IsPrimary = imgDto.IsPrimary,
                    ProductID = product.ProductID  
                };
                await unit.ProductImageRepository.AddAsync(image);
            }

            await unit.SaveAsync();

            return Ok(productDto);
        }

        [HttpPut("UpdateProduct/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDTO productDto)
        {
            if (productDto == null || !ModelState.IsValid)
                return BadRequest();

            var existingProduct = await repository.GetProductWithImagesAsync(id);
            if (existingProduct == null)
                return NotFound(new { message = "Product not found" });

            
            existingProduct.Name = productDto.Name;
            existingProduct.Price = productDto.Price;
            existingProduct.PriceAfterDiscount = productDto.PriceAfterDiscount;
            existingProduct.Descreption = productDto.Descreption;
            existingProduct.StockQuantity = productDto.StockQuantity;
            existingProduct.Rating = productDto.Rating;
            existingProduct.ImgCover = productDto.ImgCover;
            existingProduct.CategoryID = productDto.CategoryID;
            existingProduct.sub_categoryID = productDto.sub_categoryID;

            
            var newImageList = new List<ProductImage>();

            foreach (var imgDto in productDto.ProductImages)
            {
                if (imgDto.ImageID.HasValue)
                {
                    
                    var existingImage = existingProduct.ProductImages.FirstOrDefault(img => img.ImageID == imgDto.ImageID.Value);
                    if (existingImage != null)
                    {
                        existingImage.ImageURL = imgDto.ImageURL;
                        existingImage.IsPrimary = imgDto.IsPrimary;
                        newImageList.Add(existingImage); 
                    }
                }
                else
                {
                    
                    var newImage = new ProductImage
                    {
                        ImageURL = imgDto.ImageURL,
                        IsPrimary = imgDto.IsPrimary,
                        ProductID = existingProduct.ProductID
                    };
                    newImageList.Add(newImage);
                }
            }

            
            var imagesToDelete = existingProduct.ProductImages
                .Where(img => !productDto.ProductImages.Any(i => i.ImageID == img.ImageID))
                .ToList();

            foreach (var img in imagesToDelete)
            {
                await unit.ProductImageRepository.DeleteAsync(img.ImageID);
            }

            
            existingProduct.ProductImages = newImageList;

            await unit.ProductRepository.UpdateAsync(existingProduct);
            await unit.SaveAsync();

            return Ok(productDto);
        }


        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {

            Product product = await unit.ProductRepository.GetByIdAsync(id);
            if (product == null) return NotFound();
            await unit.ProductRepository.DeleteAsync(id);
            await unit.SaveAsync();
            return Ok(product);
        }

        [HttpGet("ProductsCount")]
        public async Task<IActionResult> ProductsCount()
        {
            var count = await unit.ProductRepository.CountAsync();
            return Ok(count);
        }






        [HttpGet("Search/{term}")]
        public async Task<IActionResult> Search(string term)
        {
            term = term.ToLower().Trim();
            var products = await repository.GetProductsByFuzzyMatch(term);

            // حتى لو مفيش منتجات دقيقة، نرجع List فاضية بدل NotFound
            var productDTO = mapper.Map<List<ReadProductDTO>>(products);
            return Ok(productDTO);
        }













        [HttpPost("SearchByImage")]
        public async Task<IActionResult> SearchByImage([FromForm] SearchByImageDTO model)
        {
            if (model.Image == null || model.Image.Length == 0)
                return BadRequest("Image is required");

            try
            {
                // 1. تحويل الصورة إلى Base64
                string base64Image = await ImageHelper.ConvertToBase64Async(model.Image);

                // 2. تجهيز طلب OpenAI باستخدام موديل gpt-4o (أحدث موديل)
                var requestBody = new
                {
                    model = "gpt-4o", // موديل مدعوم
                    messages = new[]
                    {
                new {
                    role = "user",
                    content = new object[]
                    {
                        new { type = "text", text = "Describe the main object in this image with one or two words." },
                        new {
                            type = "image_url",
                            image_url = new {
                                url = $"data:image/jpeg;base64,{base64Image}"
                            }
                        }
                    }
                }
            },
                    max_tokens = 100
                };

                var json = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                using var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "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");

                var response = await httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);
                var responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    return StatusCode(500, $"OpenAI Error: {responseString}");

                // 3. استخراج الكلمة من رد الموديل
                dynamic result = JsonConvert.DeserializeObject(responseString);
                string label = result?.choices?[0]?.message?.content?.ToString()?.ToLower()?.Trim();

                if (string.IsNullOrWhiteSpace(label))
                    return NotFound("Could not detect any label from the image.");

                // 4. البحث عن منتجات بالاسم المتوقع
                var matchingProducts = await repository.GetByNamedAsync(label);
                var dto = mapper.Map<List<ReadProductDTO>>(matchingProducts);

                return Ok(dto);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SearchByImage Error: {ex.Message}");
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpGet("GetTopSellingProducts")]
        public async Task<IActionResult> GetTopSellingProducts()
        {
            var orderItems = await unit.AmazonContext.OrderItems
                .Include(oi => oi.Order)
                .Include(oi => oi.Product)
                    .ThenInclude(p => p.ProductImages)
                .Where(oi => oi.Order != null && oi.Order.OrderStatus == "Success")
                .ToListAsync();

            var grouped = orderItems
                .Where(oi => oi.Product != null)
                .GroupBy(oi => new
                {
                    oi.ProductID,
                    ProductName = oi.Product.Name,
                    ProductImageUrl = oi.Product.ProductImages.FirstOrDefault()?.ImageURL
                })
                .Select(g => new
                {
                    ProductID = g.Key.ProductID,
                    ProductName = g.Key.ProductName,
                    ProductImageUrl = g.Key.ProductImageUrl,
                    TotalSold = g.Sum(oi => oi.Quantity ?? 0)
                })
                .OrderByDescending(x => x.TotalSold)
                .Take(10)
                .ToList();

            return Ok(grouped);
        }
    }
}
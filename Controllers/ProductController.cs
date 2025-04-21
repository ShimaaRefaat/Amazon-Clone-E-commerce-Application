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

        [HttpGet("GetAllProductsPagination")]
        public async Task<IActionResult> GetAllProducts(int page, int pageSize)
        {
            var products = await unit.ProductRepository.GetAllAsync(x => x.ProductImages, x => x.Reviews, x => x.product_Attributes);
            var totalCount = products.Count();
            int totalPages = (int)Math.Ceiling((decimal)totalCount / pageSize);
          
            var productDTOs = mapper.Map<List<ReadProductDTO>>(products).Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return Ok(new
            {
                data = productDTOs,
                totalCount = totalCount,
                totalPages = totalPages,
                currentPage = page
            });
        }

        //[HttpGet("GetAllProductsDesc")]
        //public async Task<IActionResult> GetAllProductsDesc(int page, int pageSize)
        //{
        //    var products = await GetAllProducts(page, pageSize);
        //    var productDTOs = products.OrderByDescending(x => x.Price).ToList();

        //    return Ok(productDTOs);

        //}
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

        [HttpPost]
        public async Task<IActionResult> AddProduct(AddProductDTO productDto)
        {
            if (productDto == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);
            Product newProduct = mapper.Map<Product>(productDto);
            await unit.ProductRepository.AddAsync(newProduct);
            await unit.SaveAsync();
            return Ok(productDto);

        }

        [HttpPut("UpdateProduct/{id}")]
        public async Task<IActionResult> Update(int id,UpdateProductDTO updateProduct)
        {
            if (updateProduct == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest();
            Product newProduct = mapper.Map<Product>(updateProduct);
            await unit.ProductRepository.UpdateAsync(newProduct);
            await unit.SaveAsync();
            return Ok(updateProduct);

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
    }
}
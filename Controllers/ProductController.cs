using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project.DTO.CategoryDTO;
using project.DTO.ProductDTOs;
using project.DTOS.ProductDTOs;
using project.Models;
using project.Repository;
using project.UnitOfWorks;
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
    }
}
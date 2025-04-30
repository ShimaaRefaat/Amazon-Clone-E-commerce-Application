using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using project.DTO.CategoryDTO;
using project.DTOS.CategoryDTO;
using project.Models;
using project.Repository;
using project.UnitOfWorks;
using System.Threading.Tasks;

namespace project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        UnitOfWork unit;
        IMapper mapper;
        CategoryRepository repository;
        public CategoryController(UnitOfWork _unit, IMapper _mapper, CategoryRepository _repository)
        {
            unit = _unit;
            mapper = _mapper;
            repository = _repository;
        }

        [HttpGet("GetAllCategories")]
        public async Task<IActionResult> GetAll()
        {
            var cat = await unit.CategoryRepository.GetAllAsync();
            if (cat == null) return NotFound();
            List<UpdateCategoryDTO> catDto = mapper.Map<List<UpdateCategoryDTO>>(cat);
            if (catDto == null) return NotFound();
            return Ok(catDto);
        }
        [HttpGet("GetAllCategoriesPagination")]
        public async Task<IActionResult> GetAll(int page, int pageSize)
        {
            var cat = await unit.CategoryRepository.GetAllAsync();
            int totalCount = cat.Count();
            int totalPages = (int)Math.Ceiling((decimal)totalCount / pageSize);
            if (cat == null) return NotFound();
            List<UpdateCategoryDTO> catDto = mapper.Map<List<UpdateCategoryDTO>>(cat).Skip((page - 1) * pageSize).Take(pageSize).ToList();
            if (catDto == null) return NotFound();
            return Ok(new
            {
                category = catDto,
                totalCount = totalCount,
                totalPages = totalPages,
                currentPage = page
            });
        }


        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            Category category = await unit.CategoryRepository.GetByIdAsync(id);
            if (category == null) return NotFound();
            AddCategoryDto categorydto = mapper.Map<AddCategoryDto>(category);
            return Ok(categorydto);
        }


        [HttpGet("GetByName/{name}")]
        public async Task<IActionResult> GetByNAme(string name)
        {
            List<Category> category = await repository.GetByNamedAsync(name);
            if (category == null) return NotFound();
            List<AddCategoryDto> categorydto = mapper.Map<List<AddCategoryDto>>(category);
            return Ok(categorydto);
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddCategoryDto categoryDto)
        {
            if (categoryDto == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);


            var existingCategory = await unit.CategoryRepository.GetAllAsync();
            bool exists = existingCategory.Any(c => c.CategoryName.ToLower() == categoryDto.CategoryName.ToLower());

            if (exists)
                return BadRequest("Category name already exists.");

            Category newCategory = mapper.Map<Category>(categoryDto);
            await unit.CategoryRepository.AddAsync(newCategory);
            await unit.SaveAsync();
            return Ok(categoryDto);
        }

        [HttpPut("UpdateCategory/{id}")]
        public async Task<IActionResult> Update(int id, UpdateCategoryDTO updateCategoryDTO)
        {
            if (updateCategoryDTO == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest();
            updateCategoryDTO.CategoryID = id;
            Category newCategory = mapper.Map<Category>(updateCategoryDTO);
            await unit.CategoryRepository.UpdateAsync(newCategory);
            await unit.SaveAsync();
            return Ok(updateCategoryDTO);

        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {

            Category category = await unit.CategoryRepository.GetByIdAsync(id);
            if (category == null) return NotFound();
            await unit.CategoryRepository.DeleteAsync(id);
            await unit.SaveAsync();
            return Ok(category);
        }

        [HttpGet("CategoriesCount")]
        public async Task<IActionResult> CategoriesCount()
        {
            var count = await unit.CategoryRepository.CountAsync();
            return Ok(count);
        }
        [HttpGet("GetCategoryDetails")]
        public async Task<ActionResult> GetCategoryDetails()
        {
            var result = await repository.GetCategoryDetails();

            var mappedResult = mapper.Map<List<CategoryDetailsDTO>>(result);

            return Ok(mappedResult);
        }
    }
}

using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using project.DTO.CategoryDTO;
using project.DTO.ProductDTOs;
using project.DTOS.SubCategoryDTOS;
using project.Models;
using project.Repository;
using project.UnitOfWorks;

namespace project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubCategoryController : ControllerBase
    {
        UnitOfWork unit;
        IMapper mapper;
        SubCategoryRepository repository;

        public SubCategoryController(UnitOfWork _unit, IMapper _mapper , SubCategoryRepository _repository)
        {
            unit = _unit;
            mapper = _mapper;
            repository = _repository;
        }
        [HttpGet("GetAllSubCategories")]
        public async Task<IActionResult> GetAllSubCategories()
        {
            var subCategories = await unit.SubCategoryRepository.GetAllAsync();
            if (subCategories == null) return NotFound();
           List <readSubcategoryDto> CategoryDtoList = mapper.Map<List<readSubcategoryDto>>(subCategories);

            return Ok(CategoryDtoList);
        }
        [HttpGet("GetAllSubCategoriesPagination")]
        public async Task<IActionResult> GetAllSubCategories(int page, int pageSize)
        {
            var subCategories = await unit.SubCategoryRepository.GetAllAsync();
            var totalCount = subCategories.Count();
            int totalPages = (int)Math.Ceiling((decimal)totalCount / pageSize);
            if (subCategories == null) return NotFound();
            List<readSubcategoryDto> CategoryDtoList = mapper.Map<List<readSubcategoryDto>>(subCategories).Skip((page - 1) * pageSize).Take(pageSize).ToList();

            return Ok(new
            {
                category = CategoryDtoList,
                totalCount = totalCount,
                totalPages = totalPages,
                currentPage = page
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            SubCategory subCategory = await unit.SubCategoryRepository.GetByIdAsync(id);

            if (subCategory == null) return NotFound();

            readSubcategoryDto categoryDto = mapper.Map<readSubcategoryDto>(subCategory);

            return Ok(categoryDto);
        }

        [HttpGet("GetByName/{name}")]
        public async Task<IActionResult> GetByNAme(string name)
        {
            List<SubCategory> subCategoryList = await repository.GetByNamedAsync(name);
            if (subCategoryList == null) return NotFound();
            List<AddSubCategoryDTO> subcategorydto = mapper.Map<List<AddSubCategoryDTO>>(subCategoryList);
            return Ok(subcategorydto);
        }

        [HttpGet("GetByCategory/{category}")]
        public async Task<IActionResult> GetByCategory(string category)
        {
            List<SubCategory> subCategoryList = await repository.GetByCategoryAsync(category);
            if (subCategoryList == null) return NotFound();
            List<AddSubCategoryDTO> subcategorydto = mapper.Map<List<AddSubCategoryDTO>>(subCategoryList);
            return Ok(subcategorydto);
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddSubCategoryDTO subcategoryDto)
        {
            if (subcategoryDto == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var existingSubategory = await unit.SubCategoryRepository.GetAllAsync();
            bool exists = existingSubategory.Any(c => c.title.ToLower() == subcategoryDto.Title.ToLower());

            if (exists)
                return BadRequest("Subcategory name already exists.");

            SubCategory newSubCategory = mapper.Map<SubCategory>(subcategoryDto);
            await unit.SubCategoryRepository.AddAsync(newSubCategory);
            await unit.SaveAsync();

            var category = await unit.CategoryRepository.GetByIdAsync(newSubCategory.CategoryID);

            return Ok(new
            {
                title = newSubCategory.title,
                categoryId = newSubCategory.CategoryID,
                //categoryName = category?.CategoryName
            });
        }
        [HttpPut("UpdateSubcategory/{id}")]
        public async Task<IActionResult> Update(int id, readSubcategoryDto updateSubCategory)
        {
            if (updateSubCategory == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest();

            var existingSubCategory = await unit.SubCategoryRepository.GetByIdAsync(id);
            if (existingSubCategory == null) return NotFound();

            existingSubCategory.title = updateSubCategory.Title;
            existingSubCategory.CategoryID = updateSubCategory.CategoryId;

            await unit.SubCategoryRepository.UpdateAsync(existingSubCategory);
            await unit.SaveAsync();

            return Ok(updateSubCategory);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {

            SubCategory subCategory = await unit.SubCategoryRepository.GetByIdAsync(id);
            if (subCategory == null) return NotFound();
            await unit.SubCategoryRepository.DeleteAsync(id);
            await unit.SaveAsync();
            return Ok(subCategory);
        }
        [HttpGet("SubcategoriesCount")]
        public async Task<IActionResult> SubcategoriesCount()
        {
            var count = await unit.SubCategoryRepository.CountAsync();
            return Ok(count);
        }
    }
}

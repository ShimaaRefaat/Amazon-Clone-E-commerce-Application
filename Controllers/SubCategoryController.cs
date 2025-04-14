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
           List <AddSubCategoryDTO> CategoryDtoList = mapper.Map<List<AddSubCategoryDTO>>(subCategories);

            return Ok(CategoryDtoList);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            SubCategory subCategory = await unit.SubCategoryRepository.GetByIdAsync(id);
            if (subCategory == null) return NotFound();
            UpdateSubCategoryDTO CategoryDto =mapper.Map<UpdateSubCategoryDTO>(subCategory);
           
            return Ok(CategoryDto);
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
            SubCategory newSubCategory = mapper.Map<SubCategory>(subcategoryDto);
            await unit.SubCategoryRepository.AddAsync(newSubCategory);
            await unit.SaveAsync();
            return Ok(newSubCategory);

        }
        [HttpPut("UpdateSubcategory/{id}")]
        public async Task<IActionResult> Update(int id,UpdateSubCategoryDTO updateSubCategory)
        {
            if (updateSubCategory == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest();
            SubCategory updatedSubCategory = mapper.Map<SubCategory>(updateSubCategory);
            await unit.SubCategoryRepository.UpdateAsync(updatedSubCategory);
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

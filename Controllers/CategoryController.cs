using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using project.DTO.CategoryDTO;
using project.Models;
using project.Repository;
using project.UnitOfWorks;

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
        [HttpGet]
        public IActionResult GetAll()
        {
            List<AddCategoryDto> catDto = mapper.Map<List<AddCategoryDto>>(unit.CategoryRepo.GetAll());
            if (catDto == null) return NotFound();
            return Ok(catDto);
        }

      

        [HttpPost]
        public IActionResult Add(AddCategoryDto categoryDto)
        {
            if (categoryDto == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest(ModelState);
            Category newCategory = mapper.Map<Category>(categoryDto);
            unit.CategoryRepo.Add(newCategory);
            unit.Save();
            return Ok(newCategory);

        }
        [HttpPut]
        public IActionResult Update(AddCategoryDto updateCategoryDTO)
        {
              if(updateCategoryDTO == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest();
               Category newCategory = mapper.Map<Category>(updateCategoryDTO);
            unit.CategoryRepo.Update(newCategory);
            unit.Save();
            return Ok();

        }
        [HttpDelete]
        public IActionResult Delete(int id) { 

        Category category = repository.GetById(id); 
            if (category == null) return NotFound();
            unit.CategoryRepo.Delete(id);
            unit.Save();
            return Ok();
        }
    }
}

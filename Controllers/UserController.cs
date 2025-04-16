using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using project.DTO.CategoryDTO;
using project.DTO.ProductDTOs;
using project.DTOS.UserDTOS;
using project.Models;
using project.Repository;
using project.UnitOfWorks;
using System.Collections.Generic;

namespace project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
    //    UnitOfWork unit;
    //    IMapper mapper;
    //    UserRepository userRepository;
    //    public UserController(UnitOfWork _unit, IMapper _mapper, UserRepository _userRepository) { 
    //    unit = _unit; 
    //        mapper = _mapper;
    //        userRepository = _userRepository;   
    //    }

    //    [HttpGet("GetAllUsers")]
    //    public async Task<IActionResult> GetAllUsers(int page, int pageSize)
    //    {
    //        var users = await unit.UserRepository.GetAllAsync();
          
    //        var totalCount = users.Count();
    //         int totalPages = (int)Math.Ceiling((decimal)totalCount / pageSize);
    //        List<ReadUserDTO> readUsers = mapper.Map<List<ReadUserDTO>>(users).Skip((page - 1) * pageSize).Take(pageSize).ToList();
    //        return Ok(new
    //        {
    //            data = readUsers,
    //            totalCount = totalCount,
    //            totalPages = totalPages,
    //            currentPage = page
    //        });
    //    }




    //    [HttpGet("GetById/{id}")]
    //    public async Task<IActionResult> GetUser(string id)
    //    {
    //        var user = await userRepository.GetByIdAsync(id);
    //        if (user == null) return NotFound();

    //        var userDto = mapper.Map<ReadUserDTO>(user); 
    //        return Ok(userDto);
    //    }

    //    [HttpPut("UpdateUser/{id}")]    
    //    public async Task<IActionResult> UpdateUser(string id, [FromBody] ReadUserDTO userDto)
    //    {
    //        if (id != userDto.Id) return BadRequest("User ID mismatch");
    //        var user = await userRepository.GetByIdAsync(id);
    //        if (user == null) return NotFound();
    //        mapper.Map(userDto, user);
    //        unit.UserRepository.UpdateAsync(user);
    //        await unit.SaveAsync();
    //        return Ok(userDto);
    //    }
        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeleteUser(string id)
        //{

        //    if (email == null) return BadRequest("Email is required.");
        //    var user = await userManager.FindByEmailAsync(email);
        //    if (user == null)
        //        return NotFound("User not found.");
        //    var result = await userManager.DeleteAsync(user);
        //    if (!result.Succeeded)
        //        return BadRequest("Failed to delete user.");
        //    return Ok("User deleted successfully.");
        //}

    }
}

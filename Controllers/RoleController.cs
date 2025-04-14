using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using project.DTOS.RoleDTOS;
using project.Models;
using project.UnitOfWorks;

namespace project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    //[Authorize(Roles = "Admin")]
    public class RolesController : ControllerBase
    {
        private readonly RoleManager<IdentityRole> roleManager;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly UnitOfWork unit;

        public RolesController(RoleManager<IdentityRole> _roleManager, UserManager<ApplicationUser> _userManager,UnitOfWork _unit)
        {
            roleManager = _roleManager;
            userManager = _userManager;
            unit = _unit;
        }
 
        [HttpPost("CreateRoles")]
        public async Task<IActionResult> CreateRoles()
        {
            string[] roles = { "Admin", "Seller", "Customer" };
            bool allRolesExist = true;

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    allRolesExist = false;
                    var result = await roleManager.CreateAsync(new IdentityRole(role));
                    if (!result.Succeeded)
                    {
                        return BadRequest($"Failed to create role '{role}'.");
                    }
                }
            }

            if (allRolesExist)
            {
                return Ok("Roles already exist.");
            }

            return Ok("Roles created successfully.");
        }
    
    [HttpPost("UpdateRole")]
        public async Task<IActionResult> UpdateRole(UpdateRoleDTO model)
          
        {
            if(model == null) return BadRequest("Model is null.");
            if(!ModelState.IsValid) return BadRequest("Model is invalid.");
            var user = await userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return NotFound("User not found.");

            var roleExists = await roleManager.RoleExistsAsync(model.RoleName);
            if (!roleExists)
                return BadRequest($"Role '{model.RoleName}' does not exist.");



            var oldRoles = await userManager.GetRolesAsync(user);

            if (oldRoles.Contains(model.RoleName))
                return BadRequest($"User already has the role '{model.RoleName}'.");


            var removeResult = await userManager.RemoveFromRolesAsync(user, oldRoles);
            if (!removeResult.Succeeded)
                return BadRequest("Failed to remove old roles.");


            var addResult = await userManager.AddToRoleAsync(user, model.RoleName);
            if (!addResult.Succeeded)
                return BadRequest("Failed to assign new role.");
           

            return Ok($"User '{model.Email}' role updated to '{model.RoleName}'.");
            
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteUser(string email)
        {
       
            if(email == null) return BadRequest("Email is required.");
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
                return NotFound("User not found.");
            var result = await userManager.DeleteAsync(user);
            if (!result.Succeeded)
                return BadRequest("Failed to delete user.");
            return Ok("User deleted successfully.");
        }
        [HttpGet("UsersCount")]
        public async Task<IActionResult> UsersCount()
        {
            int count = await unit.UserRepository.CountAsync();
            if(count == 0)
                return NotFound("No users found.");
            return Ok(count);
        }

    }
    
}





















//[HttpPost("AddRole")]
//public async Task<IActionResult> AddRole(AddRoleDTO addRoleDTO)
//{
//    if (addRoleDTO == null)
//    {
//        return BadRequest();
//    }
//    if (ModelState.IsValid)
//    {
//        IdentityRole role = new IdentityRole();
//        role.Name = addRoleDTO.RoleName;
//        IdentityResult result = await _roleManager.CreateAsync(role);

//    }
//}
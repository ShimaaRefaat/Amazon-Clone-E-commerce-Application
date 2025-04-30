using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using project.DTO.ProductDTOs;
using project.DTOS.RoleDTOS;
using project.DTOS.UserDTOS;
using project.Models;
using project.Repository;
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
        UserRepository userRepository;
        IMapper mapper;


        public RolesController(RoleManager<IdentityRole> _roleManager, UserManager<ApplicationUser> _userManager, UnitOfWork _unit, UserRepository _userRepository, IMapper _mapper)
        {
            roleManager = _roleManager;
            userManager = _userManager;
            unit = _unit;
            userRepository = _userRepository;
            mapper = _mapper;
        }

        [HttpPost("CreateRoles")]
        public async Task<IActionResult> CreateRoles()
        {
            string[] roles = { "Admin", "Seller", "Customer","Shipper" };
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

        [HttpGet("UsersCount")]
        public async Task<IActionResult> UsersCount()
        {
            int count = await unit.UserRepository.CountAsync();
            if (count == 0)
                return NotFound("No users found.");
            return Ok(count);
        }

        [HttpGet("GetAllRoles")]
        public IActionResult GetAllRoles()
        {
            var roles = roleManager.Roles
                .Select(r => new { r.Id, r.Name })
                .ToList();

            if (roles == null || !roles.Any())
                return NotFound("No roles found");

            return Ok(roles);
        }

        [HttpGet("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers(int page, int pageSize)
        {
            var users = await unit.UserRepository.GetAllAsync();

            var totalCount = users.Count();
            int totalPages = (int)Math.Ceiling((decimal)totalCount / pageSize);
            List<ReadUserDTO> readUsers = mapper.Map<List<ReadUserDTO>>(users).Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return Ok(new
            {
                data = readUsers,
                totalCount = totalCount,
                totalPages = totalPages,
                currentPage = page
            });
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetUser(string id)
        {
            var user = await userRepository.GetByIdAsync(id);
            if (user == null) return NotFound();

            var roles = await userManager.GetRolesAsync(user); 
            var roleName = roles.FirstOrDefault(); 

            if (roleName != null)
            {
                var role = await roleManager.FindByNameAsync(roleName); 
                var roleId = role?.Id; 
                var userDto = new ReadUserDTO
                {
                    Id = user.Id,
                    Email = user.Email,
                    UserName = user.UserName,
                    RoleName = roleName,
                    RoleId = roleId 
                };

                return Ok(userDto);
            }

            return NotFound("Role not found for the user.");
        }

        [HttpPut("UpdateRole/{id}")]
        public async Task<IActionResult> UpdateRole(string id, [FromBody] UpdateRoleDTO model)
        {
         
            if (model == null)
                return BadRequest("Model is null.");

            if (!ModelState.IsValid)
                return BadRequest("Model is invalid.");

            if (id != model.Id)
                return BadRequest("ID mismatch between route and body.");

            var user = await userManager.FindByIdAsync(model.Id);
            if (user == null)
                return NotFound("User not found.");

            var roleExists = await roleManager.RoleExistsAsync(model.RoleName);
            if (!roleExists)
                return BadRequest($"Role '{model.RoleName}' does not exist.");

            var role = await roleManager.FindByNameAsync(model.RoleName);
            if (role == null)
                return BadRequest($"Role '{model.RoleName}' is invalid.");

           
            var oldRoles = await userManager.GetRolesAsync(user);
            if (oldRoles.Contains(model.RoleName))
                return BadRequest($"User already has the role '{model.RoleName}'.");

            
            var removeResult = await userManager.RemoveFromRolesAsync(user, oldRoles);
            if (!removeResult.Succeeded)
            {
                return BadRequest($"Failed to remove old roles. Errors: {string.Join(", ", removeResult.Errors.Select(e => e.Description))}");
            }

            
            var addResult = await userManager.AddToRoleAsync(user, model.RoleName);
            if (!addResult.Succeeded)
            {
                return BadRequest($"Failed to assign new role. Errors: {string.Join(", ", addResult.Errors.Select(e => e.Description))}");
            }

            
            await userManager.UpdateAsync(user);

           
            return Ok(new
            {
                message = $"User '{user.UserName}' role updated to '{model.RoleName}'",
                userId = user.Id,
                newRole = model.RoleName
            });
        }

        [HttpDelete("DeleteUser/{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            try
            {
                var user = await userManager.FindByIdAsync(id);
                if (user == null)
                    return NotFound(new { message = "User not found" });

                var roles = await userManager.GetRolesAsync(user);
                if (roles.Any())
                {
                    var removeRolesResult = await userManager.RemoveFromRolesAsync(user, roles);
                    if (!removeRolesResult.Succeeded)
                    {
                        var errors = string.Join("; ", removeRolesResult.Errors.Select(e => e.Description));
                        return StatusCode(500, new { message = $"Failed to remove roles: {errors}" });
                    }
                }

                var result = await userManager.DeleteAsync(user);
                if (!result.Succeeded)
                {
                    var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                    return StatusCode(500, new { message = $"Failed to delete user: {errors}" });
                }

                return Ok(new { message = "User deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Internal server error: {ex.Message}" });
            }
        }




        [HttpGet("GetProductsBySeller/{id}")]
        public async Task<IActionResult> GetProducts(string id)
        {
            var user = await userRepository.GetByIdAsync(id);
            if (user == null)
                return NotFound("User not found.");

            List<Product> userProducts = await unit.AmazonContext.Products
                .Where(p => p.ApplicationUserId == id)
                .ToListAsync();

            if (!userProducts.Any())
                return NotFound("No products found for this user.");

            List<ReadProductDTO> userProductDTOs = mapper.Map<List<ReadProductDTO>>(userProducts);

            return Ok(userProductDTOs);
        }

    }
}
    

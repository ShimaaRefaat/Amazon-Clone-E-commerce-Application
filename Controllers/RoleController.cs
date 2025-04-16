using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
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

        //[HttpPost("UpdateRole")]
        //    public async Task<IActionResult> UpdateRole(UpdateRoleDTO model)

        //    {
        //        if(model == null) return BadRequest("Model is null.");
        //        if(!ModelState.IsValid) return BadRequest("Model is invalid.");
        //        var user = await userManager.FindByEmailAsync(model.Email);
        //        if (user == null)
        //            return NotFound("User not found.");

        //        var roleExists = await roleManager.RoleExistsAsync(model.RoleName);
        //        if (!roleExists)
        //            return BadRequest($"Role '{model.RoleName}' does not exist.");



        //        var oldRoles = await userManager.GetRolesAsync(user);

        //        if (oldRoles.Contains(model.RoleName))
        //            return BadRequest($"User already has the role '{model.RoleName}'.");


        //        var removeResult = await userManager.RemoveFromRolesAsync(user, oldRoles);
        //        if (!removeResult.Succeeded)
        //            return BadRequest("Failed to remove old roles.");


        //        var addResult = await userManager.AddToRoleAsync(user, model.RoleName);
        //        if (!addResult.Succeeded)
        //            return BadRequest("Failed to assign new role.");


        //        return Ok($"User '{model.Email}' role updated to '{model.RoleName}'.");

        //    }

        //[HttpDelete]
        //public async Task<IActionResult> DeleteUser(string email)
        //{

        //    if(email == null) return BadRequest("Email is required.");
        //    var user = await userManager.FindByEmailAsync(email);
        //    if (user == null)
        //        return NotFound("User not found.");
        //    var result = await userManager.DeleteAsync(user);
        //    if (!result.Succeeded)
        //        return BadRequest("Failed to delete user.");
        //    return Ok("User deleted successfully.");
        //}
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

            var roles = await userManager.GetRolesAsync(user); // Get the roles of the user
            var roleName = roles.FirstOrDefault(); // Get the first role if any

            if (roleName != null)
            {
                var role = await roleManager.FindByNameAsync(roleName); // Get the Role entity by its name
                var roleId = role?.Id; // Get the RoleId
                var userDto = new ReadUserDTO
                {
                    Id = user.Id,
                    Email = user.Email,
                    UserName = user.UserName,
                    RoleName = roleName,
                    RoleId = roleId // Assign the RoleId
                };

                return Ok(userDto);
            }

            return NotFound("Role not found for the user.");
        }



        //[HttpPost("UpdateRole/{id}")]
        //public async Task<IActionResult> UpdateRole(string id, [FromBody] UpdateRoleDTO model)
        //{
        //    if (model == null)
        //        return BadRequest("Model is null.");

        //    if (!ModelState.IsValid)
        //        return BadRequest("Model is invalid.");

        //    // تأكد إن الـ Id في الـ Body يطابق الـ Id في الـ Route
        //    if (id != model.Id)
        //        return BadRequest("ID mismatch between route and body.");

        //    var user = await userManager.FindByIdAsync(model.Id);
        //    if (user == null)
        //        return NotFound("User not found.");

        //    var roleExists = await roleManager.RoleExistsAsync(model.RoleName);
        //    if (!roleExists)
        //        return BadRequest($"Role '{model.RoleName}' does not exist.");

        //    // تجد RoleId بناءً على RoleName
        //    var role = await roleManager.FindByNameAsync(model.RoleName);
        //    if (role == null)
        //        return BadRequest($"Role '{model.RoleName}' is invalid.");

        //    // هنا يمكنك استخدام RoleId من role الخاصة بـ RoleName
        //    var roleId = role.Id;

        //    var oldRoles = await userManager.GetRolesAsync(user);
        //    if (oldRoles.Contains(model.RoleName))
        //        return BadRequest($"User already has the role '{model.RoleName}'.");

        //    var removeResult = await userManager.RemoveFromRolesAsync(user, oldRoles);
        //    if (!removeResult.Succeeded)
        //        return BadRequest("Failed to remove old roles.");

        //    var addResult = await userManager.AddToRoleAsync(user, model.RoleName);
        //    if (!addResult.Succeeded)
        //        return BadRequest("Failed to assign new role.");

        //    // تحديث الـ User entity بعد إضافة الدور
        //    await userManager.UpdateAsync(user);

        //    return Ok(new
        //    {
        //        message = $"User '{user.UserName}' role updated to '{model.RoleName}' with RoleId '{roleId}'",
        //        userId = user.Id,
        //        newRole = model.RoleName,
        //        newRoleId = roleId // إرسال RoleId في الاستجابة بناءً على الـ RoleName
        //    });
        //}

        [HttpPut("UpdateRole/{id}")]
        public async Task<IActionResult> UpdateRole(string id, [FromBody] UpdateRoleDTO model)
        {
            // تحقق من إذا كانت البيانات المرسلة موجودة وصحيحة
            if (model == null)
                return BadRequest("Model is null.");

            if (!ModelState.IsValid)
                return BadRequest("Model is invalid.");

            if (id != model.Id)
                return BadRequest("ID mismatch between route and body.");

            // البحث عن المستخدم
            var user = await userManager.FindByIdAsync(model.Id);
            if (user == null)
                return NotFound("User not found.");

            // التحقق من وجود الدور
            var roleExists = await roleManager.RoleExistsAsync(model.RoleName);
            if (!roleExists)
                return BadRequest($"Role '{model.RoleName}' does not exist.");

            var role = await roleManager.FindByNameAsync(model.RoleName);
            if (role == null)
                return BadRequest($"Role '{model.RoleName}' is invalid.");

            // التحقق من الأدوار الحالية للمستخدم
            var oldRoles = await userManager.GetRolesAsync(user);
            if (oldRoles.Contains(model.RoleName))
                return BadRequest($"User already has the role '{model.RoleName}'.");

            // إزالة الأدوار القديمة
            var removeResult = await userManager.RemoveFromRolesAsync(user, oldRoles);
            if (!removeResult.Succeeded)
            {
                return BadRequest($"Failed to remove old roles. Errors: {string.Join(", ", removeResult.Errors.Select(e => e.Description))}");
            }

            // إضافة الدور الجديد
            var addResult = await userManager.AddToRoleAsync(user, model.RoleName);
            if (!addResult.Succeeded)
            {
                return BadRequest($"Failed to assign new role. Errors: {string.Join(", ", addResult.Errors.Select(e => e.Description))}");
            }

            // تحديث بيانات المستخدم
            await userManager.UpdateAsync(user);

            // إرجاع نتيجة النجاح مع المعلومات الجديدة
            return Ok(new
            {
                message = $"User '{user.UserName}' role updated to '{model.RoleName}'",
                userId = user.Id,
                newRole = model.RoleName
            });
        }





        //[HttpDelete("DeleteUser/{id}")]

        //public async Task<IActionResult> DeleteUser(string id)
        //{

        //    if (id == null) return BadRequest("Email is required.");
        //    var user = await userManager.FindByIdAsync(id);
        //    if (user == null)
        //        return NotFound("User not found.");
        //    var result = await userManager.DeleteAsync(user);
        //    if (!result.Succeeded)
        //        return BadRequest("Failed to delete user.");
        //    return Ok("User deleted successfully.");
        //}
        [HttpDelete("DeleteUser/{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            try
            {
                var user = await userManager.FindByIdAsync(id);
                if (user == null)
                    return NotFound(new { message = "User not found" });

                // إزالة الـ roles من اليوزر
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

                // حذف اليوزر بعد إزالة الـ roles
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
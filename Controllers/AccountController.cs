using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using project.DTOS.AccountDTOS;
using project.DTOS.EmailDTOS;
using project.Models;
using project.Services;
using project.Sharing;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IConfiguration configuration;
        private readonly EmailService emailService;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly RoleManager<IdentityRole> roleManager;
        public AccountController(UserManager<ApplicationUser> _userManager,IConfiguration _configuration , EmailService _emailService, SignInManager<ApplicationUser> _signInManager, RoleManager<IdentityRole> _roleManager)
        {
            userManager = _userManager;
            configuration = _configuration;
            emailService = _emailService;
            signInManager = _signInManager;
            roleManager = _roleManager;
        }
       
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO registerDTO)
        {
            if (registerDTO == null) return BadRequest();
            if (await userManager.FindByNameAsync(registerDTO.UserName) is not null)
            {
                return Content("This username is already registered");
            }
            if (await userManager.FindByEmailAsync(registerDTO.Email) is not null)
            {
                return Content("This email is already registered");
            }
            if (ModelState.IsValid)
            {
                ApplicationUser user = new ApplicationUser();
                user.UserName = registerDTO.UserName;
                user.Email = registerDTO.Email;
                var result = await userManager.CreateAsync(user, registerDTO.Password);
                if (result.Succeeded)
                {
                    
                   var roleResult = await userManager.AddToRoleAsync(user, "Customer");
                    if (roleResult.Succeeded)
                    {
                        return Ok("Role has been assigned to customer");
                    }
                    else {
                        return Content($"error:  {roleResult.Errors.ToList()[0].Description}");
                    }
                }
                string token = await userManager.GenerateEmailConfirmationTokenAsync(user);
                await SendEmail(user.Email, token, "active", "Active Email", "Please click on button to activate your email");
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(error.Code, error.Description);
                }
            }
            return BadRequest(ModelState);
        }
    

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO loginDTO)
        {
            if (loginDTO == null) return BadRequest();
            if (ModelState.IsValid)
            {
                ApplicationUser DBUser = await userManager.FindByNameAsync(loginDTO.UserName);
                    //await userManager.FindByEmailAsync(loginDTO.Email);
              /*
                ApplicationUser findDbUser = await userManager.FindByEmailAsync(loginDTO.Email);
                if (findDbUser == null) { return NotFound("Invalid UserName or Email or Password"); };
                if (!findDbUser.EmailConfirmed)
                {
                        string token = await userManager.GenerateEmailConfirmationTokenAsync(findDbUser);
                      await SendEmail(findDbUser.Email, token, "active", "Active Email","Please click on button to activate your email");
                    return Content("Please confirm your email, we have send activation to your email");

                }*/
                if (DBUser != null)
                {
                    bool passwordResult = await userManager.CheckPasswordAsync(DBUser, loginDTO.Password);
                 //   var result = await signInManager.CheckPasswordSignInAsync(findDbUser, loginDTO.Password, true);
                    if (passwordResult)
                    {
                        List<Claim> userClaims = new List<Claim>();

                        userClaims.Add(new Claim(ClaimTypes.NameIdentifier, DBUser.Id));
                        userClaims.Add(new Claim(ClaimTypes.Name, DBUser.UserName));
                        userClaims.Add(new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()));
                        userClaims.Add(new Claim(JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToString()));

                        //also role
                        IList<string> userRoles = await  userManager.GetRolesAsync(DBUser);
                        foreach (var role in userRoles)
                        {
                            userClaims.Add(new Claim(ClaimTypes.Role, role));
                        }
                        SymmetricSecurityKey signInKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:SecretKey"]));
                        SigningCredentials signingCred = new SigningCredentials(signInKey, SecurityAlgorithms.HmacSha256);

                        JwtSecurityToken mytoken = new JwtSecurityToken(
                            issuer: configuration["JWT:IssuerIP"],
                            audience: configuration["JWT:AudianceIP"],
                            expires: DateTime.Now.AddHours(1),
                            claims: userClaims,
                            signingCredentials : signingCred
                            );
                        return Ok( new
                        {
                          
                            token = new JwtSecurityTokenHandler().WriteToken(mytoken),
                            expiration = DateTime.Now.AddHours(1),
                            userName = DBUser.Name,
                            IUserEmailStore = DBUser.Email
                        });
                    }
                    ModelState.AddModelError("Password", "Invalid username or password");
                }
                ModelState.AddModelError("UserName", "Invalid username or password");
            }
            return BadRequest(ModelState);
        }

        [HttpGet("Logout")]
        public async Task<IActionResult> LogOut()
        {
            await signInManager.SignOutAsync();
            return Ok("LogOut");
        }


        [HttpPost("SendEmail")]
        public async Task SendEmail(string email, string code, string compoent, string subject, string message)
        {
            var result = new EmailBodyDTO(email, "shimaareafat@gmail.com", subject,EmailStringBody.send(email,code,compoent,message));
          await  emailService.SendEmail(result);
        }

        [HttpPost("SendEmailForForgetPassword")]

        public async Task<bool> SendEmailForForgetPassword(string email)
        {
            var findUser = await userManager.FindByEmailAsync(email);
            if (findUser is null) {
                return false;
            }
            var token = await userManager.GeneratePasswordResetTokenAsync(findUser);
            await SendEmail(findUser.Email, token, "Reset-Password", "Reset Password", "Please click on button to reset your password");
            return true;

        }

        [HttpPost("ResetPassword")]
        public async Task<string> ResetPassword(ResetPasswordDTO resetPasswordDTO)
        {
           var findUser = await userManager.FindByEmailAsync(resetPasswordDTO.Email);
            if (findUser is null)
            {
                return "User not found";
            }
            var result = await userManager.ResetPasswordAsync(findUser, resetPasswordDTO.Token, resetPasswordDTO.Password);
            if (result.Succeeded)
            {
                return "Password has been reset";
            }
            return result.Errors.ToList()[0].Description;   
        }

    }
}

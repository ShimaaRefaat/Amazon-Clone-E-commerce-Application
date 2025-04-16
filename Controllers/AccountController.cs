using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using project.DTOS.AccountDTOS;
using project.DTOS.EmailDTOS;
using project.Models;
using project.Repository;
using project.Services;
using project.Sharing;
using project.UnitOfWorks;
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
        private readonly CartRepository cartrepo;

        public AccountController(UserManager<ApplicationUser> _userManager, IConfiguration _configuration, EmailService _emailService, SignInManager<ApplicationUser> _signInManager, RoleManager<IdentityRole> _roleManager, CartRepository context)
        {
            userManager = _userManager;
            configuration = _configuration;
            emailService = _emailService;
            signInManager = _signInManager;
            roleManager = _roleManager;
            cartrepo = context;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO registerDTO)
        {
            if (registerDTO == null)
                return BadRequest(new { message = "Invalid request body" });

            if (await userManager.FindByNameAsync(registerDTO.UserName) is not null)
                return BadRequest(new { message = "This username is already registered" });

            if (await userManager.FindByEmailAsync(registerDTO.Email) is not null)
                return BadRequest(new { message = "This email is already registered" });

            if (ModelState.IsValid)
            {
                ApplicationUser user = new ApplicationUser
                {
                    UserName = registerDTO.UserName,
                    Email = registerDTO.Email
                };

                var result = await userManager.CreateAsync(user, registerDTO.Password);
                if (result.Succeeded)
                {
                    // ✅ إنشاء عربة للمستخدم
                    var cart = new Cart
                    {
                        ApplicationUserId = user.Id
                    };
                    cartrepo.amazon.Carts.Add(cart);
                    await cartrepo.amazon.SaveChangesAsync();

                    var roleResult = await userManager.AddToRoleAsync(user, "Customer");
                    if (roleResult.Succeeded)
                    {
                        string token = await userManager.GenerateEmailConfirmationTokenAsync(user);
                        await SendEmail(user.Email, token, "active", "Active Email", "Please click on button to activate your email");

                        return Ok(new { message = "Registration successful. Please confirm your email." });
                    }
                    else
                    {
                        return BadRequest(new { message = roleResult.Errors.FirstOrDefault()?.Description });
                    }
                }

                return BadRequest(new { errors = result.Errors.Select(e => e.Description).ToList() });
            }

            return BadRequest(new { errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage) });
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO loginDTO)
        {
            if (loginDTO == null) return BadRequest(new { message = "Invalid" });

            if (ModelState.IsValid)
            {
                ApplicationUser DBUser = await userManager.FindByNameAsync(loginDTO.EmailOrUserName);

                if(DBUser == null)
                   DBUser = await userManager.FindByEmailAsync(loginDTO.EmailOrUserName);


                    if (DBUser == null)
                    return BadRequest(new { message = "Invalid username, email, or password" });

                if (DBUser != null)
                {
                    bool passwordResult = await userManager.CheckPasswordAsync(DBUser, loginDTO.Password);
                    if (passwordResult)
                    {
                        List<Claim> userClaims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, DBUser.Id),
                    new Claim(ClaimTypes.Name, DBUser.UserName),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToString())
                };

                        IList<string> userRoles = await userManager.GetRolesAsync(DBUser);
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
                            signingCredentials: signingCred
                        );

                        // إضافة applicationUserId بشكل منفصل عن التوكن
                        return Ok(new
                        {
                            token = new JwtSecurityTokenHandler().WriteToken(mytoken),
                            expiration = DateTime.Now.AddHours(1),
                            userName = DBUser.UserName,
                            email = DBUser.Email,

                            id= DBUser.Id

                            
                        });
                    }

                    return BadRequest(new { message = "Invalid username or password" });
                }

                return BadRequest(new { message = "Invalid username or password" });
            }

            return BadRequest(ModelState);
        }


        [HttpGet("Logout")]
        public async Task<IActionResult> LogOut()
        {
            await signInManager.SignOutAsync();
            return Ok(new { message = "Logged out successfully" });
        }

        [HttpPost("SendEmail")]
        public async Task SendEmail(string email, string code, string compoent, string subject, string message)
        {
            var result = new EmailBodyDTO(email, "shimaareafat@gmail.com", subject, EmailStringBody.send(email, code, compoent, message));
            await emailService.SendEmail(result);
        }

        [HttpPost("SendEmailForForgetPassword")]
        public async Task<IActionResult> SendEmailForForgetPassword(string email)
        {
            var findUser = await userManager.FindByEmailAsync(email);
            if (findUser is null)
                return NotFound(new { message = "User not found" });

            var token = await userManager.GeneratePasswordResetTokenAsync(findUser);
            await SendEmail(findUser.Email, token, "Reset-Password", "Reset Password", "Please click on button to reset your password");
            return Ok(new { message = "Reset password email sent" });
        }

        [HttpPost("ResetPassword")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDTO resetPasswordDTO)
        {
            if (resetPasswordDTO == null ||
                string.IsNullOrEmpty(resetPasswordDTO.UserId) ||
                string.IsNullOrEmpty(resetPasswordDTO.Token) ||
                string.IsNullOrEmpty(resetPasswordDTO.OldPassword) ||
                string.IsNullOrEmpty(resetPasswordDTO.NewPassword))
            {
                return BadRequest(new { message = "Invalid request data" });
            }

          
            var user = await userManager.FindByIdAsync(resetPasswordDTO.UserId);
            if (user == null)
                return NotFound(new { message = "User not found" });

           
            var isOldPasswordValid = await userManager.CheckPasswordAsync(user, resetPasswordDTO.OldPassword);
            if (!isOldPasswordValid)
                return BadRequest(new { message = "Old password is incorrect" });

          
            var resetResult = await userManager.ResetPasswordAsync(user, resetPasswordDTO.Token, resetPasswordDTO.NewPassword);
            if (resetResult.Succeeded)
                return Ok(new { message = "Password has been reset successfully" });

            var errors = resetResult.Errors.Select(e => e.Description).ToList();
            return BadRequest(new { message = "Password reset failed", errors });
        }


        [HttpPost("ActiveAccount")]
        public async Task<IActionResult> ActiveAccount(ActiveAccountDTO activeAccountDTO)
        {
            var findUser = await userManager.FindByEmailAsync(activeAccountDTO.Email);
            if (findUser is null)
                return BadRequest(new { message = "User not found" });

            var result = await userManager.ConfirmEmailAsync(findUser, activeAccountDTO.Token);
            if (result.Succeeded)
                return Ok(new { message = "Email confirmed successfully" });

            var token = await userManager.GenerateEmailConfirmationTokenAsync(findUser);
            await SendEmail(findUser.Email, token, "active", "Active Email", "Please click on button to activate your email");

            return BadRequest(new { message = "Invalid token. A new activation link has been sent." });
        }
    }
}

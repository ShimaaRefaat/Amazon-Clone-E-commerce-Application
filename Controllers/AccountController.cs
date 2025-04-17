using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using project.DTOS.AccountDTOS;
using project.DTOS.EmailDTOS;
using project.Models;
using project.Repository;
using project.Services;
using project.Sharing;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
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

        private static Dictionary<string, PendingUserData> pendingUsers = new();
        private static Dictionary<string, PendingResetPasswordData> pendingPasswordResets = new();

        public AccountController(
            UserManager<ApplicationUser> _userManager,
            IConfiguration _configuration,
            EmailService _emailService,
            SignInManager<ApplicationUser> _signInManager,
            RoleManager<IdentityRole> _roleManager,
            CartRepository context)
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

            if (pendingUsers.ContainsKey(registerDTO.Email))
                return BadRequest(new { message = "This email is already in pending confirmation." });

            if (await userManager.FindByNameAsync(registerDTO.UserName) != null
                || await userManager.FindByEmailAsync(registerDTO.Email) != null)
                return BadRequest(new { message = "This username or email is already registered" });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            string otp = new Random().Next(100000, 999999).ToString();

            pendingUsers[registerDTO.Email] = new PendingUserData
            {
                RegisterDTO = registerDTO,
                OTP = otp,
                ExpirationTime = DateTime.Now.AddMinutes(5)
            };

            await SendEmail(registerDTO.Email, otp, "confirm", "Email Confirmation", $"Your OTP Code is: {otp}");

            return Ok(new { message = "OTP sent to your email. Please confirm to complete registration." });
        }

        [HttpPost("confirm-otp")]
        public async Task<IActionResult> ConfirmOTP([FromBody] OTPVerificationDTO dto)
        {
            if (string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.OTP))
                return BadRequest(new { message = "Email and OTP are required." });

            if (!pendingUsers.TryGetValue(dto.Email, out var data))
                return BadRequest(new { message = "No pending registration for this email." });

            if (data.ExpirationTime < DateTime.Now)
            {
                pendingUsers.Remove(dto.Email);
                return BadRequest(new { message = "OTP expired. Please register again." });
            }

            if (data.OTP != dto.OTP)
                return BadRequest(new { message = "Invalid OTP." });

            var user = new ApplicationUser
            {
                UserName = data.RegisterDTO.UserName,
                Email = data.RegisterDTO.Email
            };

            var result = await userManager.CreateAsync(user, data.RegisterDTO.Password);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            await userManager.AddToRoleAsync(user, "Customer");

            var cart = new Cart { ApplicationUserId = user.Id };
            cartrepo.amazon.Carts.Add(cart);
            await cartrepo.amazon.SaveChangesAsync();

            string token = await userManager.GenerateEmailConfirmationTokenAsync(user);
            await SendEmail(user.Email, token, "active", "Active Email", "Please click on button to activate your email");

            pendingUsers.Remove(dto.Email);

            return Ok(new { message = "Account created successfully. Please activate your email." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO loginDTO)
        {
            if (loginDTO == null) return BadRequest(new { message = "Invalid" });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            ApplicationUser DBUser = await userManager.FindByNameAsync(loginDTO.EmailOrUserName)
                                      ?? await userManager.FindByEmailAsync(loginDTO.EmailOrUserName);

            if (DBUser == null)
                return BadRequest(new { message = "Invalid username, email, or password" });

            bool passwordResult = await userManager.CheckPasswordAsync(DBUser, loginDTO.Password);
            if (!passwordResult)
                return BadRequest(new { message = "Invalid username or password" });

            List<Claim> userClaims = new()
            {
                new Claim(ClaimTypes.NameIdentifier, DBUser.Id),
                new Claim(ClaimTypes.Name, DBUser.UserName),
                new Claim(JwtRegisteredClaimNames.Iat, DateTime.UtcNow.ToString())
            };

            var roles = await userManager.GetRolesAsync(DBUser);
            foreach (var role in roles)
                userClaims.Add(new Claim(ClaimTypes.Role, role));

            var signInKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:SecretKey"]));
            var signingCred = new SigningCredentials(signInKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: configuration["JWT:IssuerIP"],
                audience: configuration["JWT:AudianceIP"],
                expires: DateTime.Now.AddHours(5),
                claims: userClaims,
                signingCredentials: signingCred
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                expiration = DateTime.Now.AddHours(5),
                userName = DBUser.UserName,
                email = DBUser.Email,
                applicationUserId = DBUser.Id,
                role=roles.FirstOrDefault()
            });
        }

        [HttpGet("logout")]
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

        [HttpPost("SendOtpForResetPassword")]
        public async Task<IActionResult> SendOtpForResetPassword([FromQuery] string email)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
                return NotFound(new { message = "User not found" });

            string otp = new Random().Next(100000, 999999).ToString();

            pendingPasswordResets[email] = new PendingResetPasswordData
            {
                Email = email,
                OTP = otp,
                ExpirationTime = DateTime.Now.AddMinutes(5)
            };

            await SendEmail(email, otp, "reset", "Reset Password", $"Your OTP to reset password is: {otp}");

            return Ok(new { message = "OTP sent to your email." });
        }

        [HttpPost("ResetPasswordWithOtp")]
        public async Task<IActionResult> ResetPasswordWithOtp([FromBody] ResetPasswordDTO resetPasswordDTO)
        {
            if (!pendingPasswordResets.ContainsKey(resetPasswordDTO.Email))
                return BadRequest(new { message = "No reset request found for this email" });

            var pendingReset = pendingPasswordResets[resetPasswordDTO.Email];

            if (pendingReset.ExpirationTime < DateTime.Now)
            {
                pendingPasswordResets.Remove(resetPasswordDTO.Email);
                return BadRequest(new { message = "OTP expired. Please request a new one." });
            }

            if (pendingReset.OTP != resetPasswordDTO.Token)
                return BadRequest(new { message = "Invalid OTP." });

            var user = await userManager.FindByEmailAsync(resetPasswordDTO.Email);
            if (user == null)
                return BadRequest(new { message = "User not found" });

            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var result = await userManager.ResetPasswordAsync(user, token, resetPasswordDTO.Password);

            if (!result.Succeeded)
                return BadRequest(new { message = result.Errors.FirstOrDefault()?.Description });

            pendingPasswordResets.Remove(resetPasswordDTO.Email);
            return Ok(new { message = "Password has been reset successfully" });
        }

        [HttpPost("ActiveAccount")]
        public async Task<IActionResult> ActiveAccount(ActiveAccountDTO activeAccountDTO)
        {
            var findUser = await userManager.FindByEmailAsync(activeAccountDTO.Email);
            if (findUser == null)
                return BadRequest(new { message = "User not found" });

            var result = await userManager.ConfirmEmailAsync(findUser, activeAccountDTO.Token);
            if (result.Succeeded)
                return Ok(new { message = "Email confirmed successfully" });

            var newToken = await userManager.GenerateEmailConfirmationTokenAsync(findUser);
            await SendEmail(findUser.Email, newToken, "active", "Active Email", "Please click on button to activate your email");

            return BadRequest(new { message = "Invalid token. A new activation link has been sent." });
        }
    }
}

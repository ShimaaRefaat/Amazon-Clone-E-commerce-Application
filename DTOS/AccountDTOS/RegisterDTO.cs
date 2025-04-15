using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project.DTOS.AccountDTOS
{
    public class RegisterDTO
    {
        [Required(ErrorMessage = "Name must be greater than 3  and less than 20")]
        [MaxLength(20), MinLength(3)]
        public string UserName { get; set; }

        [DataType("email")]
        [EmailAddress]
        public string Email { get; set; }


        [Required, StringLength(20, MinimumLength = 8)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        //[NotMapped]
        [Compare("Password")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }


    public class PendingUserData
    {
        public RegisterDTO RegisterDTO { get; set; }
        public string OTP { get; set; }
        public DateTime ExpirationTime { get; set; }
    }


    public class OTPVerificationDTO
    {
        public string Email { get; set; }
        public string OTP { get; set; }
    }

}
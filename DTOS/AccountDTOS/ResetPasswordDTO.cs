namespace project.DTOS.AccountDTOS
{
    public class ResetPasswordDTO
    {

        public string Email { get; set; }
        public string Token { get; set; }
        public string Password { get; set; }
    }


    public class PendingResetPasswordData
    {
        public string Email { get; set; }
        public string OTP { get; set; }
        public DateTime ExpirationTime { get; set; }

    }

}
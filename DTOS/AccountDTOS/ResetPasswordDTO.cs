namespace project.DTOS.AccountDTOS
{
    public class ResetPasswordDTO
    {
    
            public string UserId { get; set; }
            public string Token { get; set; }
            public string OldPassword { get; set; }
            public string NewPassword { get; set; }
        

    }
}

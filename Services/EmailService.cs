using MimeKit;
using project.DTOS.EmailDTOS;

namespace project.Services
{
    public class EmailService
    {
        private readonly IConfiguration configuration;
        public EmailService(IConfiguration _configuration)
        {
            configuration = _configuration;
        }
      public  async Task SendEmail(EmailBodyDTO emailBodyDTO)
        {
            MimeMessage message = new MimeMessage();
            message.From.Add(new MailboxAddress( "My Ecom",configuration["EmailSettings:From"]));
            message.Subject = emailBodyDTO.Subject; 
            message.To.Add(new MailboxAddress(emailBodyDTO.To,emailBodyDTO.To));
            message.Body = new TextPart(MimeKit.Text.TextFormat.Html)
            {
                Text = emailBodyDTO.Content
            };
            using(var smtp = new MailKit.Net.Smtp.SmtpClient())
            {
                try
                {
                    await smtp.ConnectAsync(configuration["EmailSettings:Smtp"],
                       int.Parse(configuration["EmailSettings:Port"]), true);
                    await smtp.AuthenticateAsync(configuration["EmailSettings:Username"],
                        configuration["EmailSettings:Password"]);

                    await smtp.SendAsync(message);
                }
                catch(Exception ex)
                {
                    throw;
                }
                finally 
                {
                    smtp.Disconnect(true);
                    smtp.Dispose();
                   
                }
              
            }
        }
    }
}

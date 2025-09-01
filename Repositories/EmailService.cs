using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using AkFacturacionAPI.Filters;

public class EmailService
{
    private readonly MailSettings _mailSettings;

    public EmailService(IOptions<MailSettings> mailSettings)
    {
        _mailSettings = mailSettings.Value;
    }

    public async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
    {
        try
        {
            using (var client = new SmtpClient(_mailSettings.Smtp.Host, _mailSettings.Smtp.Port))
            {
                client.Credentials = new NetworkCredential(_mailSettings.Smtp.UserName, _mailSettings.Smtp.Password);
                client.EnableSsl = _mailSettings.Smtp.EnableSsl;

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_mailSettings.Smtp.From),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true,
                };

                mailMessage.To.Add(toEmail);

                await client.SendMailAsync(mailMessage);
            }
            return true; 
        }
        catch
        {
            return false;
        }
    }
}

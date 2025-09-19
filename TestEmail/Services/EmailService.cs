using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using System.Security;
using TestEmail.Models;

namespace TestEmail.Services
{
    public class EmailService(IOptions<SmtpSettings> smtp) : IEmailService
    {
        private readonly SmtpSettings _smtp = smtp.Value;

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var message = new MailMessage();
            message.From = new MailAddress(_smtp.SenderEmail, _smtp.SenderName);
            message.To.Add(to);
            message.Subject = subject;
            message.Body = body;
            message.IsBodyHtml = true;

            using var client = new SmtpClient(_smtp.Server, _smtp.Port)
            {
                Credentials = new NetworkCredential(_smtp.Username, _smtp.Password),
                EnableSsl = _smtp.UseSSL
            };
            try
            {
                await client.SendMailAsync(message);
            }
            catch (SecurityException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using MimeKit;
using MailKit.Security;
using System.Threading.Tasks;
using HealthSync.Core.Interfaces.Services;
using SmtpClient = MailKit.Net.Smtp.SmtpClient;
using HealthSync.Core.Helpers;
using Microsoft.Extensions.Options;

namespace HealthSync.Application.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }
        public async Task SendMailAsync(string email, string subject, string htmlMessage)
        {
            var mailMessage = new MimeMessage();
            mailMessage.Sender = MailboxAddress.Parse(_emailSettings.Mail);
            mailMessage.To.Add(MailboxAddress.Parse(email));
            mailMessage.Subject = subject;

            var builder = new BodyBuilder
            {
                HtmlBody = htmlMessage
            };
            mailMessage.Body = builder.ToMessageBody();

            try
            {
                using (var client = new SmtpClient())
                {
                    await client.ConnectAsync(_emailSettings.Host, _emailSettings.Port, SecureSocketOptions.StartTls);
                    await client.AuthenticateAsync(_emailSettings.Mail, _emailSettings.Password);
                    await client.SendAsync(mailMessage);
                    await client.DisconnectAsync(true);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }
    }
}
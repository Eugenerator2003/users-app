using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using UsersApp.WebApp.Models;

namespace UsersApp.WebApp.Services
{
    public class SmtpEmailSender
    {
        private readonly string fromEmail;

        private readonly string smtpServer;

        private readonly string password;

        public SmtpEmailSender(string fromEmail, string smtpServer, string password)
        {
            this.fromEmail = fromEmail;
            this.smtpServer = smtpServer;
            this.password = password;
        }

        public async Task SendAsync(MimeMessage message)
        {
            try
            {
                using var client = new SmtpClient();
                client.CheckCertificateRevocation = false;

                await client.ConnectAsync(smtpServer, 465, SecureSocketOptions.SslOnConnect);
                await client.AuthenticateAsync(fromEmail, password);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch
            {
                throw;
            }
        }
    }
}

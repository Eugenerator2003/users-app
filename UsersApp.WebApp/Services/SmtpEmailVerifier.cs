using Google.Protobuf;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using MimeKit;
using System.Net.Security;
using UsersApp.WebApp.Controllers;
using UsersApp.WebApp.Models;

namespace UsersApp.WebApp.Services
{
    public class SmtpEmailVerifier : IEmailVerifier
    {
        private readonly ApplicationDbContext db;

        private readonly string fromEmail;

        private readonly string host;

        private readonly string smtpServer;

        private readonly string password;

        public SmtpEmailVerifier(ApplicationDbContext db, string host, string fromEmail, string smtpServer, string password)
        {
            this.db = db;
            this.fromEmail = fromEmail;
            this.host = host;
            this.smtpServer = smtpServer;
            this.password = password;
        }

        public Task SendEmailAsync(User user)
        {
            var token = CreateVerificationToken(user);
            var message = GenerateMessage(user, token);
            return Send(message);
        }

        public bool Verify(string token)
        {
            ArgumentNullException.ThrowIfNullOrEmpty(token);
            if (!Guid.TryParse(token, out var guid))
            {
                return false;
            }
            var result = false;
            var verifyToken = db.VerificationTokens.Include(t => t.User).FirstOrDefault(t => t.Token == guid);
            if (verifyToken != null)
            {
                db.VerificationTokens.Remove(verifyToken);
                if (verifyToken.Expires < DateTime.Now)
                {
                    verifyToken.User!.IsVerified = true;
                    result = true;
                }
                db.SaveChanges();
            }
            return result;
        }

        private VerificationToken CreateVerificationToken(User user)
        {
            var token = new VerificationToken()
            {
                User = user,
                Token = Guid.NewGuid(),
                Expires = DateTime.Now.AddDays(1)
            };
            db.VerificationTokens.Add(token);
            db.SaveChanges();
            return token;
        }

        private MimeMessage GenerateMessage(User user, VerificationToken token)
        {
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress("Users App", fromEmail));
            email.To.Add(MailboxAddress.Parse(user.Email));
            email.Subject = "Email verification";
            email.Body = new TextPart("html") { Text = GetMessage(token) };
            return email;
        }

        private async Task Send(MimeMessage message)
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

        private string GetMessage(VerificationToken token)
        {
            var link = $"https://{host}/{nameof(AccountController).Replace("Controller", "")}/{nameof(AccountController.Verify)}?token={token.Token}";
            return "Hello! Thank you for registering in our app. Please follow the link to verify your account: " +
                   $"<a href=\"{link}\">verify</a>";
        }
    }
}

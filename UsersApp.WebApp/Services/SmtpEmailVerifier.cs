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

        private readonly string host;

        private readonly string fromEmail;

        private readonly SmtpEmailSender sender;

        public SmtpEmailVerifier(ApplicationDbContext db, string fromEmail, string host, SmtpEmailSender sender)
        {
            this.db = db;
            this.host = host;
            this.sender = sender;
            this.fromEmail = fromEmail;
        }

        public Task SendForgotPasswordEmailAsync(User user)
        {
            var token = CreateToken<ForgotPasswordToken>(user);
            var message = GenerateForgotPasswordMessage(user, token);
            return sender.SendAsync(message);
        }

        public Task SendVerificationEmailAsync(User user)
        {
            var token = CreateToken<VerificationToken>(user);
            var message = GenerateVerificationMessage(user, token);
            return sender.SendAsync(message);
        }

        public User? VerifyForgotPassword(string token)
        {
            ArgumentNullException.ThrowIfNullOrEmpty(token);
            if (!Guid.TryParse(token, out var guid))
            {
                return null;
            }
            User? user = null;
            var forgotPasswordToken = db.ForgotPasswordTokens.Include(t => t.User).FirstOrDefault(t => t.Token == guid);
            if (forgotPasswordToken != null)
            {
                if (forgotPasswordToken.Expires > DateTime.Now)
                {
                    user = forgotPasswordToken.User;
                }
            }
            return user;
        }

        public bool RedeemForgotPassword(string token)
        {
            ArgumentNullException.ThrowIfNullOrEmpty(token);
            if (!Guid.TryParse(token, out var guid))
            {
                return false;
            }
            var forgotPasswordToken = db.ForgotPasswordTokens.Include(t => t.User).FirstOrDefault(t => t.Token == guid);
            if (forgotPasswordToken != null)
            {
                db.ForgotPasswordTokens.Remove(forgotPasswordToken);
                db.SaveChanges();
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool VerifyUserAccount(string token)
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
                if (verifyToken.Expires > DateTime.Now)
                {
                    verifyToken.User!.IsVerified = true;
                    result = true;
                }
                db.SaveChanges();
            }
            return result;
        }

        private T CreateToken<T>(User user) where T : UserToken, new()
        {
            var token = new T()
            {
                User = user,
                Token = Guid.NewGuid(),
                Expires = DateTime.Now.AddDays(1)
            };
            db.Add(token);
            db.SaveChanges();
            return token;
        }

        private MimeMessage GenerateVerificationMessage(User user, VerificationToken token)
        {
            var email = GetBaseMessage(user);
            email.Subject = "Email verification";
            email.Body = new TextPart("html") { Text = GetVerifyMessage(token) };
            return email;
        }

        private MimeMessage GenerateForgotPasswordMessage(User user, ForgotPasswordToken token)
        {
            var email = GetBaseMessage(user);
            email.Subject = "Forgot password?";
            email.Body = new TextPart("html") { Text = GetForgotPasswordMessage(token) };
            return email;
        }

        private MimeMessage GetBaseMessage(User to)
        {
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress("Users App", fromEmail));
            email.To.Add(MailboxAddress.Parse(to.Email));
            return email;
        }

        private string GetVerifyMessage(VerificationToken token)
        {
            var link = $"https://{host}/{nameof(AccountController).Replace("Controller", "")}/{nameof(AccountController.Verify)}?token={token.Token}";
            return "Hello! Thank you for registering in our app. Please follow the link to verify your account: " +
                   $"<a href=\"{link}\">verify</a>";
        }

        private string GetForgotPasswordMessage(ForgotPasswordToken token)
        {
            var link = $"https://{host}/{nameof(AccountController).Replace("Controller", "")}/{nameof(AccountController.VerifyForgotPassword)}?token={token.Token}";
            return "Hello! We received a request to reset your password. Please follow the link to set a new password: " +
                   $"<a href=\"{link}\">reset password</a>. If you did not request this, please ignore this message.";
        }
    }
}

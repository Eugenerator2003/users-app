using UsersApp.WebApp.Models;

namespace UsersApp.WebApp.Services
{
    public interface IEmailVerifier
    {
        Task SendVerificationEmailAsync(User user);

        Task SendForgotPasswordEmailAsync(User user);

        bool VerifyUserAccount(string token);

        bool VerifyForgotPassword(string token);
    }
}

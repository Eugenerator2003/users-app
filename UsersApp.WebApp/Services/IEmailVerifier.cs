using UsersApp.WebApp.Models;

namespace UsersApp.WebApp.Services
{
    public interface IEmailVerifier
    {
        Task SendVerificationEmailAsync(User user);

        Task SendForgotPasswordEmailAsync(User user);

        bool VerifyUserAccount(string token);

        User? VerifyForgotPassword(string token);

        bool RemoveForgotPassword(string token);
    }
}

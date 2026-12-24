using UsersApp.WebApp.Models;

namespace UsersApp.WebApp.Services
{
    public class MockEmailVerifier : IEmailVerifier
    {
        public Task SendForgotPasswordEmailAsync(User user)
        {
            return Task.CompletedTask;
        }

        public Task SendVerificationEmailAsync(User user)
        {
            return Task.CompletedTask;
        }

        public bool VerifyForgotPassword(string token)
        {
            return true;
        }

        public bool VerifyUserAccount(string token)
        {
            return true;
        }
    }
}

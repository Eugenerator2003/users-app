using UsersApp.WebApp.Models;

namespace UsersApp.WebApp.Services
{
    public class MockEmailVerifier : IEmailVerifier
    {
        public bool RemoveForgotPassword(string token)
        {
            return false;
        }

        public Task SendForgotPasswordEmailAsync(User user)
        {
            return Task.CompletedTask;
        }

        public Task SendVerificationEmailAsync(User user)
        {
            return Task.CompletedTask;
        }

        public User? VerifyForgotPassword(string token)
        {
            return null;
        }

        public bool VerifyUserAccount(string token)
        {
            return false;
        }
    }
}

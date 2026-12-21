using UsersApp.WebApp.Models;

namespace UsersApp.WebApp.Services
{
    public class MockEmailVerifier : IEmailVerifier
    {
        public Task SendEmailAsync(User user)
        {
            return Task.CompletedTask;
        }

        public bool Verify(string token)
        {
            return true;
        }
    }
}

using UsersApp.WebApp.Models;

namespace UsersApp.WebApp.Services
{
    public interface IEmailVerifier
    {
        Task SendEmailAsync(User user);

        bool Verify(string token);
    }
}

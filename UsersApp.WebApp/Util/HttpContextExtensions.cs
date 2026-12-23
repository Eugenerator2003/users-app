using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace UsersApp.WebApp.Util
{
    public static class HttpContextExtensions
    {
        public static string? GetUserId(this HttpContext context)
        {
            return context.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
        }

        public static int? GetParsedUserId(this HttpContext context)
        {
            var idStr = context.GetUserId();
            if (idStr is not null && int.TryParse(idStr, out var id))
            {
                return id;
            }
            else
            {
                return null;
            }
        }

        public static async Task Login(this HttpContext context, int id)
        {
            Claim[] claims = [new Claim(ClaimTypes.NameIdentifier, id.ToString())];
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        }

        public static Task Logout(this HttpContext context)
        {
            return context.SignOutAsync();
        }
    }
}

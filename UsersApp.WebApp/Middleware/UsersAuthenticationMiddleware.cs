using Microsoft.AspNetCore.Authentication;
using System.Globalization;
using System.Security.Claims;
using UsersApp.WebApp.Controllers;
using UsersApp.WebApp.Models;
using UsersApp.WebApp.Services;
using UsersApp.WebApp.Util;

namespace UsersApp.WebApp.Middleware
{
    public class UsersAuthenticationMiddleware
    {
        private static readonly CultureInfo culture = CultureInfo.InvariantCulture;
        private static string[] basePaths = [
                nameof(AccountController.Login),
                nameof(AccountController.Register),
                nameof(AccountController.Verify),
                nameof(AccountController.ForgotPassword),
                nameof(AccountController.VerifyForgotPassword),
                nameof(AccountController.ResetPassword)
            ];

        private static bool IsBaseAccountPages(string path)
        {
            return basePaths.Any(p => IsEndsWith(path, p));
        }

        private static bool IsEndsWith(string path, string endWidth)
        {
            return path.EndsWith(endWidth, ignoreCase: true, culture);
        }

        private readonly RequestDelegate next;

        public UsersAuthenticationMiddleware(RequestDelegate next)
        {
            this.next = next;
        }

        public async Task Invoke(HttpContext context, ApplicationDbContext db)
        {
            bool needRedirect = false;
            var path = context.Request.Path.Value;
            if (path is not null && !IsBaseAccountPages(path))
            {
                var idStr = context.GetUserId();
                if (idStr is not null && int.TryParse(idStr, out var id))
                {
                    var user = db.Users.FirstOrDefault(u => u.Id == id);
                    if (user is null || user.IsBlocked)
                    {
                        needRedirect = true;
                    }
                }
                else
                {
                    needRedirect = true;
                }
            }
            if (needRedirect)
            {
                await context.Logout();
                context.Response.Redirect($"/{nameof(AccountController).Replace("Controller", "")}/{nameof(AccountController.Login)}");
            }
            else
            {
                await next.Invoke(context);
            }
        }
    }
}

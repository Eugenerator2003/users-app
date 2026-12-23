using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;
using UsersApp.WebApp.Controllers;
using UsersApp.WebApp.Models;
using UsersApp.WebApp.Services;

namespace UsersApp.WebApp.Middleware
{
    public class AuthentificationMiddleware
    {   
        private static bool IsBaseAccountPages(string path)
        {
            return path.Equals("/") ||
                   path.EndsWith(nameof(AccountController.Login)) || 
                   path.EndsWith(nameof(AccountController.Register)) || 
                   path.EndsWith(nameof(AccountController.Verify));
        }

        private readonly RequestDelegate next;

        public AuthentificationMiddleware(RequestDelegate next)
        {
            this.next = next;
        }

        public async Task Invoke(HttpContext context, UsersService service, BlockedIdCollection blocked)
        {
            bool needRedirect = false;
            var path = context.Request.Path.Value;
            if (path is not null && !IsBaseAccountPages(path))
            {
                var idStr = context.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
                if (idStr is not null && !blocked.IsBlocked(idStr) && int.TryParse(idStr, out var id))
                {
                    var user = service.GetUserById(id);
                    if (user is null || user.IsBlocked)
                    {
                        needRedirect = true;
                        blocked.Block(idStr);
                    }
                }
                else
                {
                    needRedirect = true;
                }
            }
            if (needRedirect)
            {
                context.Response.Redirect($"/{nameof(AccountController).Replace("Controller", "")}/{nameof(AccountController.Login)}");
            }
            else
            {
                await next.Invoke(context);
            }
        }
    }
}

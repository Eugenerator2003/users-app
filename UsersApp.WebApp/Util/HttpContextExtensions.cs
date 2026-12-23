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
    }
}

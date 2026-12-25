using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UsersApp.WebApp.Middleware;
using UsersApp.WebApp.Models;
using UsersApp.WebApp.Services;

namespace UsersApp.WebApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            DotNetEnv.Env.Load();
            var builder = WebApplication.CreateBuilder(args);
            AddServices(builder);
            var app = builder.Build();
            AddMiddleware(app);
            app.Run();
        }

        private static void AddServices(WebApplicationBuilder builder)
        {
            string fromEmail = GetEnvironmentVariable("FROM_EMAIL");
            string smtpServer = GetEnvironmentVariable("SMTP");
            string password = GetEnvironmentVariable("SMTP_PASSWORD");
            string host = GetEnvironmentVariable("HOST");
            string connectionString = GetEnvironmentVariable("CONNECTION_STRING");
            builder.Services.AddControllersWithViews();
            builder.Services.AddScoped<AccountService>();
            builder.Services.AddScoped<UsersService>();
            builder.Services.AddScoped<IUniqueValueExceptionVerifier, MySqlUniqueValueExceltionVerifier>();
            builder.Services.AddSingleton((services) =>
            {
                return new SmtpEmailSender(fromEmail, smtpServer, password);
            });
            builder.Services.AddScoped<IEmailVerifier, SmtpEmailVerifier>((services) =>
            {
                var db = services.GetRequiredService<ApplicationDbContext>();
                var sender = services.GetRequiredService<SmtpEmailSender>();
                return new SmtpEmailVerifier(db, fromEmail, host, sender);
            });
            builder.Services.AddScoped<PasswordHasher<User>>();
            builder.Services.AddDbContext<ApplicationDbContext>(opt =>
            {
                opt.UseMySQL(connectionString);
            });
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();
        }

        private static string GetEnvironmentVariable(string name)
        {
            return Environment.GetEnvironmentVariable(name) ?? throw new InvalidOperationException($"{name} variable not found.");
        }

        private static void AddMiddleware(WebApplication app)
        {
            if (!app.Environment.IsDevelopment())
            {
                app.UseHsts();
                app.UseHttpsRedirection();
            }
            app.UseRouting();
            app.UseStaticFiles();
            app.UseAuthentication();
            app.UseMiddleware<UsersAuthenticationMiddleware>();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Users}/{action=Index}/{id?}")
                .WithStaticAssets();
        }
    }
}

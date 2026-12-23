using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Data.Common;
using System.Security.Claims;
using UsersApp.WebApp.Models;
using UsersApp.WebApp.Services;
using UsersApp.WebApp.ViewModels;

namespace UsersApp.WebApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly AccountService accountService;

        public AccountController(AccountService service)
        {
            accountService = service;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            if (!accountService.RegisterUser(model.Name, model.Email, model.Password))
            {
                ModelState.AddModelError(nameof(model.Email), "Entered email is already in use");
                return View(model);
            }
            TempData["RegisterMessage"] = "You have successfully registered. Please verify your account using the link sent to your email inbox.";
            return RedirectToAction(nameof(Login));
        }

        [HttpPost]
        public IActionResult Verify(string token)
        {
            throw new NotImplementedException();
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user = accountService.Login(model.Email, model.Password);
            if (user is null)
            {
                model.StatusMessage = "Invalid email or password";
                return View(model);
            }
            await LoginWithContext(user.Id);
            return RedirectToUsersIndex();
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await LogoutWithContext();
            return RedirectToUsersIndex();
        }

        private Task LoginWithContext(int id)
        {
            Claim[] claims = [new Claim(ClaimTypes.NameIdentifier, id.ToString())];
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            return HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
        }

        private Task LogoutWithContext()
        {
            return HttpContext.SignOutAsync();
        }

        private IActionResult RedirectToUsersIndex()
        {
            return RedirectToAction(nameof(UsersController.Index), nameof(UsersController).Replace("Controller", ""));
        }
    }
}

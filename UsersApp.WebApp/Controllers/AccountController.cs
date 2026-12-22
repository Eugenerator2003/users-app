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
            Claim[] claims = [new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())];
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult Index(int page, int pageSize = 20)
        {
            var pageResult = accountService.GetUsersByPage(page, pageSize);
            var model = new IndexViewModel();
            model.PageUsers = pageResult
                .Items
                .Select(u => new UserViewModel()
                {
                    Id = u.Id,
                    Email = u.Email,
                    Name = u.Name,
                    IsBlocked = u.IsBlocked,
                    IsVerified = u.IsVerified,
                    LastLogin = u.LastLogin,
                })
                .ToList();
            model.Pagination = new PaginationViewModel(pageResult.Page, pageResult.PageSize, pageResult.TotalItems);
            return View(model);
        }

        [HttpPost]
        public IActionResult Block(SelectedUsersViewModel model)
        {
            accountService.BlockById(model.Ids);
            var userId = int.Parse(HttpContext.User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
            if (model.Ids.Contains(userId))
            {
                return RedirectToAction(nameof(Login));
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Unblock(SelectedUsersViewModel model)
        {
            accountService.UnblockById(model.Ids);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete()
        {
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult DeleteUnverified()
        {
            return RedirectToAction(nameof(Index));
        }
    }
}

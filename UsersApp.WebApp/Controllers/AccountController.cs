using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Data.Common;
using System.Security.Claims;
using UsersApp.WebApp.Models;
using UsersApp.WebApp.Services;
using UsersApp.WebApp.Util;
using UsersApp.WebApp.ViewModels;
using UsersApp.WebApp.ViewModels.Account;

namespace UsersApp.WebApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly AccountService accountService;

        public AccountController(AccountService accountService)
        {
            this.accountService = accountService;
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
            TempData["LoginPageMessage"] = "You have successfully registered. Please verify your account using the link sent to your email inbox.";
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult Verify(string token)
        {
            return View(new VerificationViewModel() { Token = token, IsBroken = false });
        }

        [HttpPost]
        public IActionResult Verify(VerificationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(new VerificationViewModel() { IsBroken = true });
            }
            if (accountService.Verify(model.Token))
            {
                TempData["LoginPageMessage"] = "You have successfully verified your email.";
                return RedirectToAction(nameof(Login));
            }
            else
            {
                model.IsBroken = true;
                return View(model);
            }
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
            if (user.IsBlocked)
            {
                model.StatusMessage = "Your are blocked";
                return View(model);
            }
            await HttpContext.Login(user.Id);
            return RedirectToUsersIndex();
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.Logout();
            return RedirectToUsersIndex();
        }

        [HttpGet]
        public IActionResult About()
        {
            var user = accountService.GetUserById(HttpContext.GetParsedUserId()!.Value)!;
            var model = new UserViewModel() { Name = user.Name, Email = user.Email, IsVerified = user.IsVerified };
            return View(model);
        }

        [HttpPost]
        public IActionResult About(UserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var id = HttpContext.GetParsedUserId()!.Value;
            if (!accountService.UpdateAccount(id, model.Email, model.Name))
            {
                ModelState.AddModelError(nameof(model.Email), "Entered email is already in use");
                return View(model);
            }
            TempData["UpdateMessage"] = "Information has been successfully changed";
            return RedirectToAction(nameof(About));
        }

        [HttpPost]
        public IActionResult ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var id = HttpContext.GetParsedUserId()!.Value;
            if (accountService.ChangePassword(id, model.OldPassword, model.NewPassword))
            {
                TempData["ChangePasswordErrorMessage"] = "Incorrect old password";
            }
            else
            {
                TempData["ChangePasswordSuccessMessage"] = "Password has been successfully changed";
            }
            return RedirectToAction(nameof(About));
        }

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View(new ForgotPasswordViewModel());
        }

        [HttpPost]
        public IActionResult ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            accountService.SendForgotPasswordMessage(model.Email);
            TempData["LoginPageMessage"] = "A link to change your password has been sent to the provided email address.";
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult VerifyForgotPassword(string token)
        {
            return View(new VerifyForgotPasswordViewModel { Token = token, IsBroken = false });
        }

        [HttpPost]
        public async Task<IActionResult> VerifyForgotPassword(VerifyForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(new VerifyForgotPasswordViewModel() { IsBroken = true });
            }
            var user = accountService.VerifyUserWithForgottenPassword(model.Token);
            if (user is not null)
            {
                await HttpContext.Login(user.Id);
                return RedirectToAction(nameof(ResetPassword));
            }
            else
            {
                model.IsBroken = true;
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> ResetPassword()
        {
            throw new NotImplementedException();
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(object o)
        {
            throw new NotImplementedException();
        }

        private IActionResult RedirectToUsersIndex()
        {
            return RedirectToAction(nameof(UsersController.Index), nameof(UsersController).Replace("Controller", ""));
        }
    }
}

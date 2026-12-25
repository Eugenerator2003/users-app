using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UsersApp.WebApp.Services;
using UsersApp.WebApp.Util;
using UsersApp.WebApp.ViewModels;
using UsersApp.WebApp.ViewModels.Users;

namespace UsersApp.WebApp.Controllers
{
    public class UsersController : Controller
    {
        private readonly UsersService service;

        public UsersController(UsersService service)
        {
            this.service = service;
        }

        [HttpGet]
        public IActionResult Index(int page, int pageSize = 20)
        {
            var pageResult = service.GetUsersByPage(page, pageSize);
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
        public async Task<IActionResult> Block(SelectedUsersViewModel model)
        {
            if (model.Ids.Count == 0)
            {
                SetIndexError();
            }
            else
            {
                service.BlockById(model.Ids);
                var userId = HttpContext.GetParsedUserId();
                SetIndexSuccess();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Unblock(SelectedUsersViewModel model)
        {
            if (model.Ids.Count == 0)
            {
                SetIndexError();
            }
            else
            {
                service.UnblockById(model.Ids);
                SetIndexSuccess();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(SelectedUsersViewModel model)
        {
            if (model.Ids.Count == 0)
            {
                SetIndexError();
            }
            else
            {
                service.DeleteById(model.Ids);
                SetIndexSuccess();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUnverified()
        {
            service.DeleteUnverified();
            SetIndexSuccess();
            return RedirectToAction(nameof(Index));
        }

        private void SetIndexError()
        {
            TempData["IndexPageError"] = "The operation cannot be performed. No user has been selected";
        }

        private void SetIndexSuccess()
        {
            TempData["IndexPageSuccess"] = "The operation was completed successfully";
        }
    }
}

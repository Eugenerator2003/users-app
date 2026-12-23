using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UsersApp.WebApp.Services;
using UsersApp.WebApp.ViewModels;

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
            service.BlockById(model.Ids);
            var userId = GetUserId();
            //if (model.Ids.Contains(userId))
            //{
            //    return RedirectToAction(nameof(Login));
            //}
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Unblock(SelectedUsersViewModel model)
        {
            service.UnblockById(model.Ids);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(SelectedUsersViewModel model)
        {
            service.DeleteById(model.Ids);
            var userId = GetUserId();
            //if (model.Ids.Contains(userId))
            //{
            //    return RedirectToAction(nameof(Login));
            //}
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUnverified()
        {
            service.DeleteUnverified();
            var userId = GetUserId();
            //if (service.GetUserById(userId) is null)
            //{
            //    return RedirectToAction(nameof(Login));
            //}
            return RedirectToAction(nameof(Index));
        }

        private int GetUserId()
        {
            return int.Parse(HttpContext.User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value);
        }
    }
}

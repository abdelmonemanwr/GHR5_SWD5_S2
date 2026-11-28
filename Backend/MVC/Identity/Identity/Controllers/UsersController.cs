using Identity.Services.Abstraction;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Controllers
{
    public class UsersController : Controller
    {
        private readonly IUsersService usersService;

        public UsersController(IUsersService usersService)
        {
            this.usersService = usersService;
        }

        [HttpGet]
        public IActionResult ShowAllUsers(int PageNumber = 1, int PageSize = 10)
        {
            PageNumber = Math.Max(1, PageNumber);
            PageSize = Math.Clamp(PageSize, 1, 100);

            var appUsersVM = usersService.GetAllUsers(PageSize, PageNumber);

            ViewBag.PageNumber = PageNumber;
            ViewBag.PageSize = PageSize;
            ViewBag.TotalCount = usersService.GetUsersCount();

            return View("ShowAllUsers", appUsersVM);
        }
    }
}

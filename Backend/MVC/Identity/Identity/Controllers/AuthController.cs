using Identity.Models;
using Identity.Services.Abstraction;
using Identity.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService authService;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;

        public AuthController(UserManager<ApplicationUser> userManager, IAuthService authService, SignInManager<ApplicationUser> signInManager)
        {
            this.userManager = userManager;
            this.authService = authService;
            this.signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View("Register");
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel registerVM)
        {
            if (!ModelState.IsValid)
            {
                return View("Register", registerVM);
            }

            var applicationUser = authService.CreateApplicationUser(registerVM);

            var identityResult = await userManager.CreateAsync(applicationUser, registerVM.Password);
            if (!identityResult.Succeeded)
            {
                foreach(var error in identityResult.Errors)
                {
                    ModelState.AddModelError(error.Code, error.Description);
                }
                return View("Register", registerVM);
            }

            await signInManager.SignInAsync(applicationUser, false);

            return RedirectToAction("ShowAllUsers", "Users");
        }
    }
}

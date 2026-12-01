using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using recipesDATA.Entities;
using recipesWEB.ViewModels.User;

namespace recipesWEB.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<User> signInManager;
        private readonly UserManager<User> userManager;

        public AccountController(SignInManager<User> signInManager, UserManager<User> userManager)
        {
            this.signInManager = signInManager;
            this.userManager = userManager;
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            var result = await signInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, lockoutOnFailure: false);
            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Recipe");
            }
            ModelState.AddModelError("", "invalid username or password");
            return View(model);
        }
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
    }
}

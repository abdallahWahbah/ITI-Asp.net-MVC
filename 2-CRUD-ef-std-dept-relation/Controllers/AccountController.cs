using _2_CRUD_ef_std_dept_relation.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace _2_CRUD_ef_std_dept_relation.Controllers
{
    public class AccountController : Controller 
    {
        UserManager<IdentityUser> userManager; // add "builder.Services.AddIdentity<IdentityUser, IdentityRole>()" in program.cs
        SignInManager<IdentityUser> signInManager;
        public AccountController(UserManager<IdentityUser> _userManager, SignInManager<IdentityUser> _signInManager) 
        { 
            userManager = _userManager;
            signInManager = _signInManager;
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM model)
        {
            if (ModelState.IsValid)
            {
                IdentityUser user = new IdentityUser() { UserName = model.UserName, Email = model.UserName };
                var res = await userManager.CreateAsync(user, model.Password);
                if (res.Succeeded)
                {
                    await userManager.AddToRoleAsync(user, "Student");
                    return RedirectToAction("Login");
                }
                foreach(var item in res.Errors)
                {
                    ModelState.AddModelError("", item.Description);
                }
            }
            return View(model);
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginVM model)
        {
            Console.WriteLine(model.UserName);
            Console.WriteLine(model.Password);
            if (ModelState.IsValid)
            {
                var res = await signInManager.PasswordSignInAsync(model.UserName, model.Password, false, false);
                if (res.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }
                ModelState.AddModelError("", "Invalid Email or Password");
            }
            return View(model);
        }
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
    }
}

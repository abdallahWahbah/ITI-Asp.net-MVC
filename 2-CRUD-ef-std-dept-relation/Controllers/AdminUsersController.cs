using _2_CRUD_ef_std_dept_relation.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace _2_CRUD_ef_std_dept_relation.Controllers
{
    [Authorize(Roles = "Admin")] // only role = "admin" has access to this controller
    public class AdminUsersController : Controller  // "Admin" can list all users
    {
        UserManager<IdentityUser> userManager; // add "builder.Services.AddIdentity<IdentityUser, IdentityRole>()" in program.cs
        RoleManager<IdentityRole> roleManager;
        public AdminUsersController(UserManager<IdentityUser> _userManager, RoleManager<IdentityRole> _roleManager)
        {
            userManager = _userManager;
            roleManager = _roleManager;
        }
        public IActionResult Index()
        {
            var users = userManager.Users.Select(user => new UserVM()
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email
            }).ToList();
            return View(users);
        }
        public async Task<IActionResult> Delete(string id)
        {
            var res = await userManager.FindByIdAsync(id);
            if (res != null) await userManager.DeleteAsync(res);
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> UserDetails(string id)
        {
            var user = await userManager.FindByIdAsync(id);
            return View(user);
        }
        public IActionResult ShowAllRoles()
        {
            var roles = roleManager.Roles.ToList();
            return View(roles);
        }
        public async Task<IActionResult> ShowUserRoles(string id)
        {
            var user = await userManager.FindByIdAsync(id);
            var userRoles = await userManager.GetRolesAsync(user);
            ViewBag.UserName = user.UserName;
            ViewBag.Id = user.Id;
            return View(userRoles);
        }
    }
}

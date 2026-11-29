using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using StudentIdentityApp.Models;
using StudentIdentityApp.ViewModels;
namespace StudentIdentityApp.Controllers {
    public class AccountController : Controller {
        private readonly UserManager<ApplicationUser> _um;
        private readonly SignInManager<ApplicationUser> _sm;
        public AccountController(UserManager<ApplicationUser> um, SignInManager<ApplicationUser> sm) { _um = um; _sm = sm; }
        [HttpGet] public IActionResult Register() => View();
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel m) {
            if (ModelState.IsValid) {
                var user = new ApplicationUser { UserName = m.Email, Email = m.Email, FirstName = m.FirstName, LastName = m.LastName };
                var res = await _um.CreateAsync(user, m.Password);
                if (res.Succeeded) { await _um.AddToRoleAsync(user, "Student"); await _sm.SignInAsync(user, false); return RedirectToAction("Index", "Students"); }
                foreach (var e in res.Errors) ModelState.AddModelError("", e.Description);
            }
            return View(m);
        }
        [HttpGet] public IActionResult Login() => View();
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel m) {
            if (ModelState.IsValid) {
                var res = await _sm.PasswordSignInAsync(m.Email, m.Password, false, false);
                if (res.Succeeded) return RedirectToAction("Index", "Students");
                ModelState.AddModelError("", "Email немесе құпиясөз қате");
            }
            return View(m);
        }
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout() { await _sm.SignOutAsync(); return RedirectToAction("Login"); }
    }
}

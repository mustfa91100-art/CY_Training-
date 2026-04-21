using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using CY_Training.Models;
using CY_Training.ViewModels;

namespace CY_Training.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<Users> _signInManager;
        private readonly UserManager<Users> _userManager;

        public AccountController(SignInManager<Users> signInManager, UserManager<Users> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        //  عرض صفحة التسجيل 
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        
        [HttpPost]
        public async Task<IActionResult> Register(RegisterVM model)
        {
            if (ModelState.IsValid)
            {
               
                var existingUser = await _userManager.FindByEmailAsync(model.Email);
                if (existingUser != null)
                {
                    ModelState.AddModelError("", "عفواً، هذا الحساب موجود بالفعل. حاول تسجيل الدخول.");
                    return View(model);
                }

                var user = new Users
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FullName = model.Name
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToAction("Index", "Home");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View(model);
        }

        //   صفحة الدخول 
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // معالجة عملية الدخول 
        [HttpPost]
        public async Task<IActionResult> Login(LoginVM model)
        {
            if (ModelState.IsValid)
            {
               
                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);
                if (result.Succeeded)
                {
                    return RedirectToAction("Index", "Home");
                }
                ModelState.AddModelError("", "خطأ في بيانات الدخول.. تأكد من الإيميل أو كلمة السر");
            }
            return View(model);
        }

        // تسجيل الخروج
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
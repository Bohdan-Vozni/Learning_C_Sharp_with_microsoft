using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Shop.Data;
using Shop.Data.interfaces;
using Shop.Data.Models;
using Shop.ViewModels;
using System.Linq;

namespace Shop.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDBContent _content;
        

        public AccountController(AppDBContent content)
        {
            _content = content;
        }

        [HttpGet]
        public IActionResult Login()
        {
            var loggedInUser = HttpContext.Session.GetString("User");

            if (!string.IsNullOrEmpty(loggedInUser))
            {
                return RedirectToAction("personal_account", "Dashboard");
            }
            else
            {       
               return View();
            }

            
        }

        [HttpPost]
        public IActionResult Login (User model)
        {
            if (ModelState.IsValid)
            {
                // пошук користувача в базі даних і перевіка чи є такий коритсувач нада реалізувати
                var user = _content.User.FirstOrDefault(u => u.login == model.name && u.password == model.password);

                if (user != null)
                {
                    HttpContext.Session.SetString("User", user.name);
                    ViewBag.UserLoggerIn = true;
                    return RedirectToAction("personal_account", "Dashboard");
                }

                ModelState.AddModelError("", "Error password or Login");
            }

            return View(model);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("User");
            ViewBag.UserLoggerIn = false;
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult SignUp ()
        {
            return View();
        }

        [HttpPost] //реалізувати логіку додавання нового користувача
        public IActionResult SignUp(User model)
        {
           // _content.AddRange();
            
            
            return View();
        }
    }
}

using Invigilator_System.DataAccess;
using Invigilator_System.Domain.Model;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Crypto.Generators;
using BCrypt.Net;
namespace Invigilator_System.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Account/Login
        public IActionResult Login() => View();

        // POST: /Account/Login

        // POST: /Account/Login
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Please enter email and password.";
                return View(model);
            }

            // 1. Check in Users table (Admin login)
            var user = _context.Users.FirstOrDefault(u => u.Email == model.Email);
            if (user != null && BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
            {
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("Role", "Admin");
                return RedirectToAction("Index", "Allocation"); // Admin dashboard
            }

            // 2. Check in Invigilator table (Invigilator login)
            var invigilator = _context.Invigilators.FirstOrDefault(i => i.Email == model.Email);
            if (invigilator != null)
            {
                // You must store a hashed password for invigilators in DB.
                // Let's assume you added `PasswordHash` column to Invigilator table

                if (BCrypt.Net.BCrypt.Verify(model.Password, invigilator.PasswordHash))
                {
                    HttpContext.Session.SetInt32("UserId", invigilator.Id);
                    HttpContext.Session.SetString("Role", "Invigilator");
                    return RedirectToAction("Dashboard", "Invigilator"); // ✅ Redirect to invigilator dashboard
                }
            }

            ViewBag.Error = "Invalid email or password.";
            return View(model);
        }



        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }

}

using Invigilator_System.DataAccess;
using Invigilator_System.Domain.Model;
using Invigilator_System.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;

namespace Invigilator_System.Controllers
{
    [AuthorizeAdmin]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
       
        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }
        //
        // GET: /Admin/Create
        public IActionResult CreateAdmin()
        {
            return View("CreateAdmin");
        }

        // POST: /Admin/Create

        [HttpPost]
        public IActionResult CreateAdmin(User model)
        {
            // 🔧 Tell ASP.NET to ignore validation on Role
            ModelState.Remove("Role");
            ModelState.Remove("PasswordHash");
            ModelState.Remove("InvigilatorId");
            ModelState.Remove("Availabilities");
            if (ModelState.IsValid)
            {
                if (string.IsNullOrWhiteSpace(model.PlainPassword))
                {
                    ModelState.AddModelError("PlainPassword", "Password is required.");
                    return View(model);
                }

                // ✅ Hash the input password
                model.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.PlainPassword);
                model.Role = "Admin";

                _context.Users.Add(model);
                _context.SaveChanges();

                return RedirectToAction("Login", "Account");
            }

            // 🔍 Debug output
            foreach (var state in ModelState)
            {
                foreach (var error in state.Value.Errors)
                {
                    Console.WriteLine($"{state.Key}: {error.ErrorMessage}");
                }
            }

            return View(model); // Not "Login" — return the same view with errors        }

        }

        [HttpGet]
        public IActionResult CreateInvigilator()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateInvigilator(CreateInvigilatorViewModel model)
           
        {
            ModelState.Remove("Status");
            ModelState.Remove("SubmittedDate");
            if (ModelState.IsValid)
            {
                // Check if email already exists in Invigilator table
                if (_context.Invigilators.Any(i => i.Email == model.Email))
                {
                    ModelState.AddModelError("Email", "An invigilator with this email already exists.");
                    return View(model);
                }

                var invigilator = new Invigilator
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    Phone = model.Phone,
                    Position = model.Position,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.PlainPassword)
                };

                _context.Invigilators.Add(invigilator);
                _context.SaveChanges();

                return RedirectToAction("Index", "Allocation"); // ✅ Or your success page
            }

            return View(model);
        }

    }

}

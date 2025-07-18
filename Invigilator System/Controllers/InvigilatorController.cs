using Invigilator_System.DataAccess;
using Invigilator_System.Domain.Model;
using Microsoft.AspNetCore.Mvc;

namespace Invigilator_System.Controllers
{
    public class InvigilatorController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InvigilatorController(ApplicationDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public IActionResult Dashboard()
        {
            if (HttpContext.Session.GetString("Role") != "Invigilator")
            {
                return RedirectToAction("Login", "Account");
            }

            int? invigilatorId = HttpContext.Session.GetInt32("UserId");

            var availabilities = _context.Availabilities
                .Where(a => a.InvigilatorId == invigilatorId)
                .ToList();

            var allocations = _context.Allocations
                .Where(a => a.InvigilatorId == invigilatorId)
                .ToList();

            ViewBag.Availabilities = availabilities;
            ViewBag.Allocations = allocations;

            return View();
        }
        [HttpPost]
        public IActionResult SetAvailability(DateTime[] dates)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            // Clear existing availability to avoid duplicates (optional)
            var existing = _context.Availabilities.Where(a => a.UserId == userId);
            _context.Availabilities.RemoveRange(existing);

            foreach (var date in dates)
            {
                _context.Availabilities.Add(new Availability
                {
                    UserId = userId.Value,
                    AvailableDate = date
                });
            }

            _context.SaveChanges();
            return RedirectToAction("Availability");
        }
        public IActionResult MyAllocations()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var data = _context.Allocations
                        .Where(a => a.InvigilatorId == userId)
                        .ToList();

            return View(data); // Views/Invigilator/MyAllocations.cshtml
        }

        [HttpGet]
        public IActionResult Availability()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            var model = _context.Availabilities
                .Where(a => a.UserId == userId)
                .Select(a => a.AvailableDate)
                .ToList();

            return View(model); // Views/Invigilator/Availability.cshtml
        }
    }

}

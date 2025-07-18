using Invigilator_System.DataAccess;
using Invigilator_System.Domain.Model;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Invigilator_System.Controllers
{
    public class AvailabilityController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AvailabilityController(ApplicationDbContext context) => _context = context;

        public IActionResult Availability()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var availableDates = _context.Availabilities
                .Where(a => a.InvigilatorId == userId).ToList();
            return View(availableDates);
        }

        [HttpPost]
        public IActionResult SetAvailability(DateTime[] dates)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            foreach (var date in dates)
            {
                _context.Availabilities.Add(new Availability
                {
                    InvigilatorId = userId.Value,
                    AvailableDate = date
                });
            }

            _context.SaveChanges();
            return RedirectToAction("Availability");
        }
    }

}

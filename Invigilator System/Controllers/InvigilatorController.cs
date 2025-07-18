using Invigilator_System.DataAccess;
using Invigilator_System.Domain.Model;
using Invigilator_System.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Invigilator_System.Controllers
{
    [AuthorizeInvigilator]
    public class InvigilatorController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InvigilatorController(ApplicationDbContext context)
        {
            _context = context;
        }
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public IActionResult SubmitAvailability(List<string> AvailableDays)
        //{
        //    var email = HttpContext.Session.GetString("Email");
        //    if (string.IsNullOrEmpty(email))
        //        return RedirectToAction("Login", "Account");

        //    var invigilator = _context.Invigilators.FirstOrDefault(i => i.Email == email);
        //    if (invigilator == null)
        //        return RedirectToAction("Login", "Account");

        //    // Clear old availability if you want
        //    var existing = _context.Availabilities.Where(a => a.InvigilatorId == invigilator.Id);
        //    _context.Availabilities.RemoveRange(existing);

        //    // Save new availability
        //    foreach (var day in AvailableDays)
        //    {
        //        _context.Availabilities.Add(new Availability
        //        {
        //            InvigilatorId = invigilator.Id,
        //            Day = Enum.Parse<DayOfWeek>(day), // ✅ Fix: convert string to enum
        //            SubmittedDate = DateTime.Now,
        //            Status = "Pending"
        //        });
        //    }

        //    _context.SaveChanges();
        //    // ✅ This tells the view to show the card after submission
        //    TempData["ShowStatusCard"] = true;
        //    return RedirectToAction("Dashboard");
        //}

        [HttpGet]
        //public IActionResult Dashboard()
        //{
        //    var email = HttpContext.Session.GetString("Email");
        //    if (string.IsNullOrEmpty(email))
        //        return RedirectToAction("Login", "Account");

        //    var invigilator = _context.Invigilators.FirstOrDefault(i => i.Email == email);
        //    if (invigilator == null)
        //        return RedirectToAction("Login", "Account");

        //    var availabilities = _context.Availabilities
        //        .Where(a => a.InvigilatorId == invigilator.Id)
        //        .OrderBy(a => a.Day)
        //        .ToList();

        //    var model = new CreateInvigilatorViewModel
        //    {
        //        Email = invigilator.Email,
        //        FullName = invigilator.FullName,
        //        SubmittedDate = availabilities.FirstOrDefault()?.SubmittedDate,
        //        Status = availabilities.FirstOrDefault()?.Status,
        //        AvailableDays = availabilities.Select(a => a.Day.ToString()).ToList()
        //    };

        //    return View(model);
        //}

        public async Task<IActionResult> Dashboard()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var invigilator = await _context.Invigilators.FindAsync(userId);
            if (invigilator == null)
                return RedirectToAction("Login", "Account");

            var availabilities = await _context.Availabilities
                .Where(a => a.InvigilatorId == userId)
                .Select(a => a.Day.ToString())
                .ToListAsync();

            var latest = await _context.Availabilities
                .Where(a => a.InvigilatorId == userId)
                .OrderByDescending(a => a.SubmittedDate)
                .FirstOrDefaultAsync();

            var viewModel = new CreateInvigilatorViewModel
            {
                FullName = invigilator.FullName,
                Email = invigilator.Email,
                AvailableDays = availabilities,
                SubmittedDate = latest?.SubmittedDate,
                Status = latest?.Status
            };

            ViewBag.ShowStatusCard = availabilities.Any();
            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitAvailability(List<string> AvailableDays)
        {
            var invigilatorId = HttpContext.Session.GetInt32("UserId");
            if (invigilatorId == null || AvailableDays == null || !AvailableDays.Any())
                return RedirectToAction("Dashboard");

            // Remove previous entries (optional depending on business logic)
            var existing = _context.Availabilities.Where(a => a.InvigilatorId == invigilatorId);
            _context.Availabilities.RemoveRange(existing);

            foreach (var day in AvailableDays)
            {
                _context.Availabilities.Add(new Availability
                {
                    InvigilatorId = invigilatorId.Value,
                    Day = Enum.Parse<DayOfWeek>(day),
                    SubmittedDate = DateTime.Now,
                    Status = "Pending"
                });
            }

            await _context.SaveChangesAsync();
            TempData["ShowStatusCard"] = true;

            return RedirectToAction("Dashboard");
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
                .Where(a => a.InvigilatorId == userId)
                .Select(a => a.AvailableDate)
                .ToList();

            return View(model); // Views/Invigilator/Availability.cshtml
        }
    }

}

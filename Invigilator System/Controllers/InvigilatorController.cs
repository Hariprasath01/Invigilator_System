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
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SubmitAvailability(List<string> AvailableDays)
        {
            var email = HttpContext.Session.GetString("Email");
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Account");

            var invigilator = _context.Invigilators.FirstOrDefault(i => i.Email == email);
            if (invigilator == null)
                return RedirectToAction("Login", "Account");

            // Clear old availability if you want
            var existing = _context.Availabilities.Where(a => a.InvigilatorId == invigilator.Id);
            _context.Availabilities.RemoveRange(existing);

            // Save new availability
            foreach (var day in AvailableDays)
            {
                _context.Availabilities.Add(new Availability
                {
                    InvigilatorId = invigilator.Id,
                    Day = Enum.Parse<DayOfWeek>(day), // ✅ Fix: convert string to enum
                    SubmittedDate = DateTime.Now,
                    Status = "Pending"
                });
            }

            _context.SaveChanges();
            // ✅ This tells the view to show the card after submission
            TempData["ShowStatusCard"] = true;
            return RedirectToAction("Dashboard");
        }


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
        [HttpGet]
        public IActionResult Dashboard()
        {
            if (HttpContext.Session.GetString("Role") != "Invigilator")
                return RedirectToAction("Login", "Account");

            var email = HttpContext.Session.GetString("Email");
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Account");

            var invigilator = _context.Invigilators
                .Include(i => i.Availabilities)
                .FirstOrDefault(i => i.Email == email);

            if (invigilator == null)
                return RedirectToAction("Login", "Account");

            var latest = invigilator.Availabilities
                .OrderByDescending(a => a.SubmittedDate)
                .FirstOrDefault();

            var viewModel = new CreateInvigilatorViewModel
            {
                FullName = invigilator.FullName,
                Email = invigilator.Email,
                SubmittedDate = latest?.SubmittedDate,
                Status = latest?.Status ?? "Pending"
            };

            ViewBag.ShowStatusCard = true;
            return View(viewModel);
        }


        //recent
        //public IActionResult Dashboard()
        //{

        //    if (HttpContext.Session.GetString("Role") != "Invigilator")
        //    {
        //        return RedirectToAction("Login", "Account");
        //    }
        //    var email = HttpContext.Session.GetString("Email");
        //    if (string.IsNullOrEmpty(email))
        //        return RedirectToAction("Login", "Account");

        //    var invigilator = _context.Invigilators
        //        .Include(i => i.Availabilities)
        //        .FirstOrDefault(i => i.Email == email);

        //    if (invigilator == null)
        //        return RedirectToAction("Login", "Account");
        //    // or show error
        //    var availabilities = _context.Availabilities
        //        .Where(a => a.InvigilatorId == invigilator.Id)
        //        .OrderBy(a => a.Day)
        //        .ToList();
        //    var viewModel = new CreateInvigilatorViewModel
        //    {
        //        FullName = invigilator.FullName,
        //        Email = invigilator.Email,
        //        SubmittedDate = invigilator.Availabilities.FirstOrDefault()?.SubmittedDate,
        //        Status = invigilator.Availabilities.FirstOrDefault()?.Status ?? "Pending"
        //    };
        //    ViewBag.ShowStatusCard = TempData["ShowStatusCard"] ?? false;


        //    return View(viewModel);
        //}

        [HttpPost]
        public IActionResult SetAvailability(DateTime[] dates)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            // Clear existing availability to avoid duplicates (optional)
            var existing = _context.Availabilities.Where(a => a.InvigilatorId == userId);
            _context.Availabilities.RemoveRange(existing);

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

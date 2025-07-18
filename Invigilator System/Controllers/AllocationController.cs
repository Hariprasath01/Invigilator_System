using Invigilator_System.DataAccess;
using Invigilator_System.Domain.Interface;
using Invigilator_System.Domain.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Invigilator_System.Controllers
{
    [AuthorizeAdmin]
    public class AllocationController : Controller
    {
        private readonly IAllocationService _allocationService;
        private readonly ApplicationDbContext _context; // ✅ Add this

        public AllocationController(IAllocationService allocationService, ApplicationDbContext context)
        {
            _allocationService = allocationService;
            _context = context;


        }
        //[HttpPost]
        //public async Task<IActionResult> ApproveAvailability(int invigilatorId)
        //{
        //    var availabilities = await _context.Availabilities
        //        .Where(a => a.InvigilatorId == invigilatorId)
        //        .ToListAsync();

        //    foreach (var availability in availabilities)
        //    {
        //        availability.Status = "Approved";
        //    }

        //    await _context.SaveChangesAsync();

        //    return RedirectToAction("Index");
        //}


        //[HttpPost]
        //public async Task<IActionResult> CancelAvailability(int invigilatorId)
        //{
        //    var availabilities = await _context.Availabilities
        //        .Where(a => a.InvigilatorId == invigilatorId)
        //        .ToListAsync();

        //    foreach (var availability in availabilities)
        //    {
        //        availability.Status = "Pending";
        //    }

        //    await _context.SaveChangesAsync();

        //    return RedirectToAction("Index");
        //}
        [HttpPost]
        public async Task<IActionResult> ApproveAvailability(int id)
        {
            var availability = await _context.Availabilities.FindAsync(id);
            if (availability != null)
            {
                availability.Status = "Approved";
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> CancelAvailability(int id)
        {
            var availability = await _context.Availabilities.FindAsync(id);
            if (availability != null)
            {
                availability.Status = "Pending";
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }



        [HttpPost]
        public async Task<IActionResult> UpdateAvailabilityStatus(int invigilatorId, string status)
        {
            var availabilities = await _context.Availabilities
                .Where(a => a.InvigilatorId == invigilatorId)
                .ToListAsync();

            if (availabilities.Any())
            {
                foreach (var availability in availabilities)
                {
                    availability.Status = status; // Either "Approved" or "Pending"
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }


        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("Role") != "Admin")
                return RedirectToAction("Login", "Account");

            var availabilityGroups = await _context.Availabilities
                .Include(a => a.Invigilator)
                .GroupBy(a => a.InvigilatorId)
                .ToListAsync();

            var model = availabilityGroups.Select(group =>
            {
                var first = group.First();
                return new AdminInvigilatorCardViewModel
                {
                    AvailabilityId = first.Id,
                    FullName = first.Invigilator.FullName,
                    Email = first.Invigilator.Email,
                    AvailableDays = group.Select(g => g.Day.ToString()).ToList(),
                    Status = first.Status
                };
            }).ToList();

            return View(model);
        }


        //public async Task<IActionResult> GenerateDraft()
        //{
        //    var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + 1); // Monday
        //    await _allocationService.GenerateDraftAsync(startOfWeek);
        //    return RedirectToAction("Index");
        //}

        public async Task<IActionResult> Publish(int id)
        {
            await _allocationService.PublishAllocationAsync(id);
            return RedirectToAction("Index");
        }
        //public async Task<IActionResult> Index()
        //{
        //    var userId = HttpContext.Session.GetInt32("UserId");
        //    if (userId == null)
        //    {
        //        return RedirectToAction("Login", "Account");
        //    }

        //    var allocations = await _allocationService.GetAllocationsForInvigilatorAsync(userId.Value);
        //    return View(allocations);
        //}



        public IActionResult MyAllocations()
            {
                var userId = HttpContext.Session.GetInt32("UserId");
                var data = _context.Allocations
                            .Where(a => a.InvigilatorId == userId)
                            .ToList();
                return View(data);
            }
        }


    }


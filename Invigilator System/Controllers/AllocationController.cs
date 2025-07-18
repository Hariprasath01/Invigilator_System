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
        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Session.GetString("Role");
            if (role != "Admin")
                return RedirectToAction("Login", "Account");

            var invigilatorCards = await _context.Invigilators
                .Include(i => i.Availabilities)
                .Where(i => i.Availabilities.Any()) // Only those who submitted
                .Select(i => new AdminInvigilatorCardViewModel
                {
                    FullName = i.FullName,
                    Email = i.Email,
                    Status = i.Availabilities.OrderByDescending(a => a.SubmittedDate).First().Status,
                    AvailableDays = i.Availabilities.Select(a => a.Day.ToString()).ToList()
                }).ToListAsync();

            return View(invigilatorCards); // Create view with cards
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


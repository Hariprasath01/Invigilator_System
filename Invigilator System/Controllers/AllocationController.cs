using Invigilator_System.Domain.Interface;
using Microsoft.AspNetCore.Mvc;

namespace Invigilator_System.Controllers
{
    public class AllocationController : Controller
    {
        private readonly IAllocationService _allocationService;

        public AllocationController(IAllocationService allocationService)
        {
            _allocationService = allocationService;
        }

        public async Task<IActionResult> Index()
        {
            var allocations = await _allocationService.GetAllocationsForInvigilatorAsync(1); // Example
            return View(allocations);
        }

        public async Task<IActionResult> GenerateDraft()
        {
            var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek + 1); // Monday
            await _allocationService.GenerateDraftAsync(startOfWeek);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Publish(int id)
        {
            await _allocationService.PublishAllocationAsync(id);
            return RedirectToAction("Index");
        }
    }

}

using Invigilator_System.DataAccess;
using Invigilator_System.Domain.Interface;
using Invigilator_System.Domain.Model;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invigilator_System.Service
{
    public class AllocationService : IAllocationService
    {
        private readonly ApplicationDbContext _context;

        public AllocationService(ApplicationDbContext context)
        {
            _context = context;
        }
        public async Task ApproveAllocationAsync(int allocationId)
        {
            var allocation = await _context.Allocations.FindAsync(allocationId);
            if (allocation == null)
                throw new Exception("Allocation not found");

            if (allocation.Status != AllocationStatus.Draft)
                throw new Exception("Only draft allocations can be approved");

            allocation.Status =AllocationStatus.Approved;
            _context.Allocations.Update(allocation);
            await _context.SaveChangesAsync();
        }

        public async Task PublishAllocationAsync(int allocationId)
        {
            var allocation = await _context.Allocations.FindAsync(allocationId);
            if (allocation == null)
                throw new Exception("Allocation not found");

            if (allocation.Status != AllocationStatus.Approved)
                throw new Exception("Only approved allocations can be published");

            allocation.Status = AllocationStatus.Published;
            _context.Allocations.Update(allocation);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Allocation>> GetAllocationsForInvigilatorAsync(int invigilatorId)
        {
            return await _context.Allocations
                .Include(a => a.Venue)
                .Include(a => a.Invigilator)
                .Where(a => a.InvigilatorId == invigilatorId && a.Status == AllocationStatus.Published)
                .OrderBy(a => a.Date)
                .ToListAsync();
        }
        //public async Task GenerateDraftAsync(DateTime weekStart)
        //{
        //    var invigilators = await _context.Invigilators.Include(i => i.Availabilities).ToListAsync();
        //    var venues = await _context.Venues.Where(v => v.IsActive).ToListAsync();

        //    var allocations = new List<Allocation>();
        //    foreach (var venue in venues)
        //    {
        //        var day = weekStart.DayOfWeek;
        //        var invigilator = invigilators.FirstOrDefault(i =>
        //            i.Availabilities.Any(a => a.Day== day) &&
        //            !_context.Allocations.Any(al => al.InvigilatorId == i.Id && al.Date == weekStart));

        //        if (invigilator != null)
        //        {
        //            allocations.Add(new Allocation
        //            {
        //                InvigilatorId = invigilator.Id,
        //                VenueId = venue.Id,
        //                Date = weekStart,
        //                Status = AllocationStatus.Draft
        //            });
        //        }

        //        weekStart = weekStart.AddDays(1); // Next day
        //    }

        //    _context.Allocations.AddRange(allocations);
        //    await _context.SaveChangesAsync();
        //}
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invigilator_System.Domain.Model
{
    // Domain/Entities/Allocation.cs
    public class Allocation
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int InvigilatorId { get; set; }
        public int VenueId { get; set; }
        public AllocationStatus Status { get; set; }

        public Invigilator Invigilator { get; set; }
        public Venue Venue { get; set; }
    }
    public enum AllocationStatus
    {
        Draft,
        Approved,
        Published
    }
}

//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Invigilator_System.Domain.Model
//{
//    // Domain/Entities/Allocation.cs
//    public class Allocation
//    {
//        public int Id { get; set; }
//        public int UserId { get; set; }
//        public string Venue { get; set; }
//        public DateTime Date { get; set; }
//        public string Status { get; set; } // "Draft", "Published"

//        // ✅ Add these navigation properties
//        public Invigilator Invigilator { get; set; }

//        public Venue Venue { get; set; }
//    }

//}

using System;
using Invigilator_System.Domain.Model;

namespace Invigilator_System.Domain.Model
{
    public class Allocation
    {
        public int Id { get; set; }

        public int InvigilatorId { get; set; }

        public int VenueId { get; set; }

        public DateTime Date { get; set; }


        // ✅ Add these navigation properties
        public Invigilator Invigilator { get; set; }
        public AllocationStatus Status { get; set; } // ✅ Use the enum here
        public Venue Venue { get; set; }
    }
}

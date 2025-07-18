using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invigilator_System.Domain.Model
{
    public class AdminInvigilatorCardViewModel
    {
        public int AvailabilityId { get; set; }  // ← REQUIRED

        public string FullName { get; set; }
        public string Email { get; set; }
        public string Status { get; set; }
        public List<string> AvailableDays { get; set; }
        public DateTime? SubmittedDate { get; set; }
        public int InvigilatorId { get; set; } // needed for backend actions

    }

}

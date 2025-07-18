using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invigilator_System.Domain.Model
{
    // Domain/Entities/Availability.cs
    public class Availability
    {
        public int Id { get; set; }
        //public int UserId { get; set; }
        public DateTime AvailableDate { get; set; }
        public DayOfWeek Day { get; set; }
        // Foreign key to Invigilator
        [ForeignKey("Invigilator")]

        public int InvigilatorId { get; set; }

        // ✅ Required navigation property
        public Invigilator Invigilator { get; set; }
        public string Status { get; set; }

        public DateTime? SubmittedDate { get; set; }
    }

}

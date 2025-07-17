using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invigilator_System.Domain.Model
{
    // Domain/Entities/Venue.cs
    public class Venue
    {
        public int Id { get; set; }
        public string BlockName { get; set; }
        public string HallNumber { get; set; }
        public int Capacity { get; set; }
        public bool IsActive { get; set; }
    }

}

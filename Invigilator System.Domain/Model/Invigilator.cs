using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invigilator_System.Domain.Model
{
    // Domain/Entities/Invigilator.cs
    public class Invigilator
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        // ✅ Collection of availabilities
        public string PasswordHash { get; set; }
        public string Position { get; set; }
        public ICollection<Availability> Availabilities { get; set; }
        public ICollection<Allocation> Allocations { get; set; }

    }

}

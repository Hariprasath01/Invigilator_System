using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invigilator_System.Domain.Model
{
    public class User
    {
        public int Id { get; set; }
        [Required]
        public string FullName { get; set; }
        public string Email { get; set; }
        //[Required]
        public string PasswordHash { get; set; }

        public string Role { get; set; } // "Admin" or "Invigilator"
        [NotMapped]
       
        [Required(ErrorMessage = "Password is required")]
        public string PlainPassword { get; set; }
        public string Position { get; set; } // For Invigilators
        public int? InvigilatorId { get; set; } // ✅ Make nullable if not always required
        public ICollection<Availability> Availabilities { get; set; }
    }

}

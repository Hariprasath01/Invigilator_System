using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Invigilator_System.Domain.Model
{
    public class AdminInvigilatorCardViewModel
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Status { get; set; }
        public List<string> AvailableDays { get; set; }
    }

}

using System.ComponentModel.DataAnnotations;

namespace Invigilator_System.ViewModels
{
    public class CreateInvigilatorViewModel
    {
        [Required]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Phone { get; set; }

        [Required]
        public string Position { get; set; }

        [Required]
        public string PlainPassword { get; set; }
    }
}

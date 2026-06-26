using System.ComponentModel.DataAnnotations;

namespace ClinicAppointmentBookingWebsite.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Doctor name is required")]
        [Display(Name = "Doctor Name")]
        [StringLength(100, ErrorMessage = "Doctor name cannot exceed 100 characters")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Please enter a valid phone number")]
        public string Phone { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Bio cannot exceed 500 characters")]
        public string Bio { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a specialty")]
        public int SpecialtyId { get; set; }

        public Specialty? Specialty { get; set; }

        public ICollection<Appointment>? Appointments { get; set; }
    }
}
using System.ComponentModel.DataAnnotations;

namespace ClinicAppointmentBookingWebsite.Models
{
    public class Specialty
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Specialty Name")]
        public string Name { get; set; } = string.Empty;

        public ICollection<Doctor>? Doctors { get; set; }
    }
}
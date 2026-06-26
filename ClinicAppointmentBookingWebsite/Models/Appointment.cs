using System.ComponentModel.DataAnnotations;
using ClinicAppointmentBookingWebsite.Data;

namespace ClinicAppointmentBookingWebsite.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        public int DoctorId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime AppointmentDate { get; set; }

        [Required]
        [DataType(DataType.Time)]
        public TimeSpan AppointmentTime { get; set; }

        public string Status { get; set; } = "Pending";

        public string? Notes { get; set; }

        // Navigation Properties
        public Doctor? Doctor { get; set; }

        public ApplicationUser? User { get; set; }  
    }
}
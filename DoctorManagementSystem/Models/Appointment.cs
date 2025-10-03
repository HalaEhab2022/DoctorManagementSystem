using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace DoctorManagementSystem.Models
{
    
    public class Appointment
    {
        [Key]
        public int AppointmentId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public DateTime Date { get; set; } 
        public DateTime Time { get; set; }
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;


    }
}

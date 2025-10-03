namespace DoctorManagementSystem.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Age { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public int SpecializationId { get; set; }
        public Specialization specialization { get; set; } = null!;
        public string Img { get; set; } = string.Empty;
        public List<Appointment> Appointments { get; set; }

    }
}

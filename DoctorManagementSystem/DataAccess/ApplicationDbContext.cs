using DoctorManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace DoctorManagementSystem.DataAccess
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Specialization> specializations { get; set; }
        public DbSet<Appointment> appointments { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=DoctorManagementSystem;Integrated Security=True;Connect Timeout=30;" +
                "Encrypt=True;Trust Server Certificate=True;");
        }
    }
}

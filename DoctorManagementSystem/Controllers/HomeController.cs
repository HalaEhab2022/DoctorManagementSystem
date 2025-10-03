using System.Diagnostics;
using System.Numerics;
using AspNetCoreGeneratedDocument;
using DoctorManagementSystem.DataAccess;
using DoctorManagementSystem.Models;
using DoctorManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private ApplicationDbContext _context = new();
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public ViewResult Doctors(FilterDoctorVM filterDoctorVM, int page=1)
        {
            var doctors = _context.Doctors.Include(e => e.specialization).AsQueryable();

            if(filterDoctorVM.name is not null)
            {
                doctors = doctors.Where(e => e.Name.Contains(filterDoctorVM.name));
                ViewBag.name = filterDoctorVM.name;
            }
            //if (specialization is not null)
            //{
            //    doctors = doctors.Where(e => e.specialization.Name.Contains(specialization));
            //}
            if (filterDoctorVM.specializationId is not null)
            {
                doctors = doctors.Where(e => e.SpecializationId == filterDoctorVM.specializationId);
                ViewBag.specializationId = filterDoctorVM.specializationId;
            }

            ViewBag.totalPages = Math.Ceiling(doctors.Count() / 3.0);
            ViewBag.currentPage = page;
            doctors = doctors.Skip((page - 1) * 3).Take(3);

            var specializations = _context.specializations.AsQueryable();
            ViewBag.specializations = specializations.AsEnumerable();

            return View(doctors.AsEnumerable());
        }


        public ViewResult BookAppointment(int id)
        {
            var doctor = _context.Doctors.FirstOrDefault(e=>e.Id==id);
            return View(doctor);
        }


        [HttpPost]
        public IActionResult BookAppointment(int doctorId, Appointment appointment)
        {

            _context.appointments.Add(new Appointment() {  DoctorId = doctorId, AppointmentId = appointment.AppointmentId, PatientName = appointment.PatientName, Date = appointment.Date, Time = appointment.Time });
            _context.SaveChanges();
            return RedirectToAction("Appointments");
        }

        public IActionResult Appointments()
        {
            var appointments = _context.appointments.Include(e => e.Doctor).ToList();
            return View(appointments);
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

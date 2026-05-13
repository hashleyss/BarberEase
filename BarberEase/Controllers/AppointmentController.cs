using BarberEase.Data;
using BarberEase.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BarberEase.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AppointmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.Barbers = _context.Barbers.ToList();
            ViewBag.Services = _context.Services.ToList();

            return View();
        }

        [HttpPost]
        public IActionResult Create(Appointment appointment)
        {
            using var transaction = _context.Database.BeginTransaction();

            try
            {
                appointment.Status = "Pending";

                _context.Appointments.Add(appointment);

                var barber = _context.Barbers.Find(appointment.BarberId);

                barber.IsAvailable = false;

                _context.AuditLogs.Add(new AuditLog
                {
                    ActionName = "Appointment Created",
                    Description = "Customer booked appointment"
                });

                _context.SaveChanges();

                transaction.Commit();

                TempData["Success"] = "Appointment Booked";

                return RedirectToAction("History");
            }
            catch
            {
                transaction.Rollback();

                TempData["Error"] = "Transaction Failed";

                return RedirectToAction("Index");
            }
        }

        public IActionResult History()
        {
            var appointments = _context.Appointments
                .Include(x => x.Barber)
                .Include(x => x.Service)
                .ToList();

            return View(appointments);
        }
    }
}
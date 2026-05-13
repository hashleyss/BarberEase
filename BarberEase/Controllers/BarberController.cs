using BarberEase.Data;
using BarberEase.Models;
using Microsoft.AspNetCore.Mvc;

namespace BarberEase.Controllers
{
    public class BarberController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BarberController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View(_context.Barbers.ToList());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Barber barber)
        {
            _context.Barbers.Add(barber);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
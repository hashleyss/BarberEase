using Microsoft.AspNetCore.Mvc;

namespace BarberEase.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
using Microsoft.AspNetCore.Mvc;

namespace BarberEase.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

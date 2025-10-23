using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using T2_Aguilar_Sebastian.Models;

namespace T2_Aguilar_Sebastian.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        // ... (código existente del controlador)

        public IActionResult Privacy()
        {
            return View();
        }

        // --- AGREGA ESTOS 3 MÉTODOS ---

        public IActionResult Peru()
        {
            return View();
        }

        public IActionResult Mundo()
        {
            return View();
        }

        public IActionResult Destacados()
        {
            return View();
        }

        // ... (código existente del controlador)
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TechStore.Context;
using TechStore.Models;

namespace TechStore.Controllers
{
    public class HomeController : Controller
    {
        private readonly AplicacionDBContext context;

        public HomeController(AplicacionDBContext context)
        {
            this.context = context;
        }

        public IActionResult Index()
        {
            var productos = context.Productos.OrderByDescending(p => p.Id).Take(4).ToList();

            return View(productos);
        }

        public IActionResult Bienvenida()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

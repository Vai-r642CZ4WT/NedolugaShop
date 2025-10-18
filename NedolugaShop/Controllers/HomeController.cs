using Microsoft.AspNetCore.Mvc;

using System.Diagnostics;

using KnafeShop.Models;


namespace KnifeShop.Controllers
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
            ProductRepozitor productsRepozitor = new();
            List<Product> products = productsRepozitor.GetAll();
            
            return View(products);
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Details(int id)
        {
            Product item = new ProductRepozitor().GetById(id);
            return View(item);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Test()
        {
            return Content("<h1>Knife</h1>", "text/html");
        }
    }
}

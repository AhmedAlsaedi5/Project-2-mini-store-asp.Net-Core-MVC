using Microsoft.AspNetCore.Mvc;
using MINI_STORE.Models;
using System.Diagnostics;

namespace MINI_STORE.Controllers
{
    public class HomeController : Controller
    {

        private readonly ILogger<HomeController> _logger;

        private static dynamic[] _categories =
        {
            new { Id = 0, Name = "≈·ﬂ— Ê‰Ì« ", Icon = "fa-solid fa-bolt-lightning" },
            new { Id = 1, Name = "„·«»”", Icon = "fa-solid fa-shirt" },
            new { Id = 2, Name = "ﬂ »", Icon = "fas fa-book-open" }
        };

        private static dynamic[] _products =
        {
            new { CategoryId = 0, Name = "Â« › –ﬂÌ", Price = 2500, Description = "Â« › –ﬂÌ »ﬂ«„Ì—« ⁄«·Ì… «·œﬁ…", Image = "phone.png" },

            new { CategoryId = 0, Name = "Õ«”Ê» „Õ„Ê·", Price = 4500, Description = "Õ«”Ê» „Œ’’ ··„ÿÊ—Ì‰", Image = "laptop.png" },

            new { CategoryId = 1, Name = "ﬁ„Ì’ ﬁÿ‰Ì", Price = 150, Description = "ﬁ„Ì’ „—ÌÕ Ê’Ì›Ì", Image = "shirt.png" },

            new { CategoryId = 2, Name = "ﬂ «» »—„Ã…", Price = 90, Description = "œ·Ì· ‘«„· · ⁄·„ «·»—„Ã…", Image = "book.png" }
        };

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            ViewBag.CategoriesList = _categories;
            return View();
        }

        public IActionResult Products(int id)
        {
            var filtered = _products.Where(p=> p.CategoryId == id).ToList();

            ViewBag.FilteredProducts = filtered;
            ViewBag.CategoryName = _categories[id];

            return View();
        }

        public IActionResult Details(string name) 
        {
            var product = _products.FirstOrDefault(p=> p.Name == name);

            if (product == null)
                return NotFound();

			ViewBag.Product = product;

			return View("Details");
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

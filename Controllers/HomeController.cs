using Microsoft.AspNetCore.Mvc;
using MINI_STORE.Models;
using System.Diagnostics;
using MINI_STORE.Data;
using Microsoft.EntityFrameworkCore;


namespace MINI_STORE.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }


        private static dynamic[] _categories =
        {
            new { Id = 0, Name = "ÅáßÑÊæäíÇÊ", Icon = "fa-solid fa-bolt-lightning" },
            new { Id = 1, Name = "ãáÇÈÓ", Icon = "fa-solid fa-shirt" },
            new { Id = 2, Name = "ßÊÈ", Icon = "fas fa-book-open" }
        };

        private static dynamic[] _products =
        {
            new { CategoryId = 0, Name = "åÇÊÝ Ðßí", Price = 2500, Description = "åÇÊÝ Ðßí ÈßÇãíÑÇ ÚÇáíÉ ÇáÏÞÉ", Image = "phone.png" },

            new { CategoryId = 0, Name = "ÍÇÓæÈ ãÍãæá", Price = 4500, Description = "ÍÇÓæÈ ãÎÕÕ ááãØæÑíä", Image = "laptop.png" },

            new { CategoryId = 1, Name = "ÞãíÕ ÞØäí", Price = 150, Description = "ÞãíÕ ãÑíÍ æÕíÝí", Image = "shirt.png" },

            new { CategoryId = 2, Name = "ßÊÇÈ ÈÑãÌÉ", Price = 90, Description = "Ïáíá ÔÇãá áÊÚáã ÇáÈÑãÌÉ", Image = "book.png" }
        };



        public IActionResult Index()
        {
            HttpContext.Session.SetString("UserName", "Ahmed");
            HttpContext.Session.SetInt32("UserId", 1);



            CookieOptions options = new CookieOptions();
            options.Expires = DateTime.Now.AddDays(7);
            Response.Cookies.Append("User", "Ahmed", options);

            ViewBag.CategoriesList = _context.Categories.ToList();
       
            return View();
        }

        public IActionResult Products(int id)
        {
            var filtered = _context.Products.Where(p=> p.CategoryId == id).ToList();

            var category = _context.Categories.First(c=> c.Id == id);
            ViewBag.CategoryName = category.Name;

            return View(filtered);
        }

        public IActionResult Details(int id) 
        {
            var product = _context.ProductDetails.Include(p => p.Product).
                FirstOrDefault(p => p.ProductId == id);

            if (product == null)
                return NotFound();

			ViewBag.Product = product;

            return View("Details", product);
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

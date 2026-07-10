using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MINI_STORE.Data;
using MINI_STORE.Models;



namespace MINI_STORE.Controllers
{
    public class ProductsDetailsController : Controller
    {
        private readonly AppDbContext _context;
        public ProductsDetailsController(AppDbContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {
            var productDetails = _context.ProductDetails.Include(p => p.Product).ToList();

            return View(productDetails);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Products = _context.Products.ToList();
            return View();
        }


        [HttpPost]
        public IActionResult Create(ProductDetails productDetails)
        {
           
            if(ModelState.IsValid)
            {
                _context.ProductDetails.Add(productDetails);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }


            return View("Create");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var productDetails = _context.ProductDetails.Find(id);
            ViewBag.Products = _context.Products.ToList();

            if (productDetails == null)
            {
                return NotFound();
            }

            return View(productDetails);
        }

        [HttpPost]
        public IActionResult Edit(ProductDetails productDetails)
        {
            _context.ProductDetails.Update(productDetails);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var productDetails = _context.ProductDetails.Find(id);

            if (productDetails != null)
            {
                _context.Remove(productDetails);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        public IActionResult Details() 
        {

            return View();
        }
    }
}

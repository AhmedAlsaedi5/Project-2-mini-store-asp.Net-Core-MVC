using Microsoft.AspNetCore.Mvc;
using MINI_STORE.Models;
using MINI_STORE.Data;
using MINI_STORE.ViewModels;
using Microsoft.AspNetCore.Authorization;


namespace MINI_STORE.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductsController(AppDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }


        [Route("dashboard")]

        public IActionResult Index(string searchTerm)
        {
            string name = HttpContext.Session.GetString("UserName")?.ToString() ?? "Not Found";
            int? id = HttpContext.Session.GetInt32("UserId");
            Console.WriteLine($"UserName: {name}, UserId: {id}");

            string lan = Request.Cookies["User"]?.ToString() ?? "Not Found";
            Console.WriteLine(lan);


            Response.Cookies.Append("Customer", "Ahmed");

            var productsQuery = _context.Products.AsQueryable();

            if(!string.IsNullOrEmpty(searchTerm)) 
            {
                productsQuery = productsQuery.Where(p => p.Name.Contains(searchTerm));
                ViewBag.CurrentSearch = searchTerm;
            }
            

            var vm = new DashboardProductViewModel
            {
                ProductsList = productsQuery.ToList(),
                Product = new Product()
            };

            var Categories = _context.Categories.ToList();
            ViewBag.Categories = Categories;

            return View(vm);
        }

        [HttpPost]
        public IActionResult Create(DashboardProductViewModel vm)
        {

            if (!ModelState.IsValid)
            if (!ModelState.IsValid)
            {
                vm.ProductsList = _context.Products.ToList();
                ViewBag.Categories = _context.Categories.ToList();

                return View("Index", vm);
            }


            if (vm.Product.ImageFile != null)
            {
                string uploadFolder = Path.Combine(_webHostEnvironment.WebRootPath, "Images");

                if(!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }

                string extention = Path.GetExtension(vm.Product.ImageFile.FileName);
                string uniqueFileName = Guid.NewGuid().ToString() + extention;

                string Filepath = Path.Combine(uploadFolder, uniqueFileName);

                vm.Product.Image = uniqueFileName;

                using (FileStream fileStream = new FileStream(Filepath, FileMode.Create))
                {
                    vm.Product.ImageFile.CopyTo(fileStream);
                }
            }    


            _context.Products.Add(vm.Product);
            _context.SaveChanges();
            

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var product = _context.Products.Find(id);

            if (product != null)
            {
                _context.Remove(product);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var product = _context.Products.Find(id);
            var Categories = _context.Categories.ToList();

            ViewBag.Categories = Categories;

            if (product == null) 
            {
                return NotFound();
            }

            return View(product);
        }

        [HttpPost]
        public IActionResult EditProduct(Product product)
        {
            _context.Products.Update(product);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

    }
}

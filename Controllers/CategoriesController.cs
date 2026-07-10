using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MINI_STORE.Data;
using MINI_STORE.Models;
using MINI_STORE.ViewModels;
using System.Runtime.Intrinsics.X86;

namespace MINI_STORE.Controllers
{
    [Authorize]
    public class CategoriesController : Controller
    {
        private readonly AppDbContext _context;
        public CategoriesController(AppDbContext context) 
        {
            this._context = context;
        }
        public IActionResult Index()
        {
            var vm = new DashboardCatgoryViewModel
            {
                Category = new Category(),
                CategoriesList = _context.Categories.ToList()

            };
          
            return View(vm);
        }

        [HttpPost]
        public IActionResult Create(DashboardCatgoryViewModel vm)
        {
            bool isExists = _context.Categories.Any(c => c.Name == vm.Category.Name);

            if (isExists)
            {
                ModelState.AddModelError("Category.Name", "اسم الفئة موجودة بالفعل");
            }

            if (!ModelState.IsValid)
            {
                vm.CategoriesList = _context.Categories.ToList();

                return View("Index", vm);
            }

            _context.Categories.Add(vm.Category);
            _context.SaveChanges();

            return RedirectToAction("Index"); 
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Text.Json;
using MINI_STORE.Models;
using MINI_STORE.ViewModels;
using MINI_STORE.Data;



public class CartController : Controller
{
    private readonly AppDbContext _context;

    public CartController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }
    // دالة إضافة المنتج إلى السلة
    public IActionResult AddToCart(int id)
    {
           var product = _context.Products.Find(id);
           if (product == null) return NotFound();

        var Count = HttpContext.Session.GetInt32("counter") ?? 0;

        Count++;

        HttpContext.Session.SetInt32("counter", Count);

        var cartJson = HttpContext.Session.GetString("ShoppingCart");
        List<CartItemViewModel> cart = new List<CartItemViewModel>();

        if (!string.IsNullOrEmpty(cartJson))
        {
            cart = JsonSerializer.Deserialize<List<CartItemViewModel>>(cartJson);
        }

        var existingItem = cart.FirstOrDefault(c => c.ProductId == id);
        if (existingItem != null)
        {
            existingItem.Quantity++;
        }
        else
        {
            cart.Add(new CartItemViewModel
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Price = product.Price,
                Quantity = 1,
                Image = product.Image,
            });
        }

        HttpContext.Session.SetString("ShoppingCart", JsonSerializer.Serialize(cart));

        return RedirectToAction("Details", "Home", new { id = id });
    }
}
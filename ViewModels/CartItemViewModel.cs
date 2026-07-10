using MINI_STORE.Models;

namespace MINI_STORE.ViewModels
{
    public class CartItemViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public string? Image {  get; set; }
    }
}

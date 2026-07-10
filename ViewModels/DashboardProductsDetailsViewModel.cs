using MINI_STORE.Models;

namespace MINI_STORE.ViewModels
{
    public class DashboardProductsDetailsViewModel
    {
        public ProductDetails ProductDetails { get; set; }
        public List<ProductDetails> ProductsDetailsList { get; set; }

        public List<Product> ProductsList { get; set; }
        public Product Product { get; set; }    
    }
}

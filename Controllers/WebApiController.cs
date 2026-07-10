using Microsoft.AspNetCore.Mvc;
using MINI_STORE.ViewModels;
using System.Net.Http;

namespace MINI_STORE.Controllers
{
    [ApiExplorerSettings(IgnoreApi = true)]
    public class WebApiController : Controller
    {
        private readonly HttpClient _httpClient;

        public WebApiController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public IActionResult Index()
        {
            return View();
        }

        [Route("ProductsApi")]
        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var json = await _httpClient.GetFromJsonAsync<List<ApiProductViewModel>>
                (
                "https://fakestoreapi.com/products"
                );
            return View(json);
        }
    }
}

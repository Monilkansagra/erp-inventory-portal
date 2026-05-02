using API_CONSUME.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace API_CONSUME.Controllers
{
    public class CustomerViewController : Controller
    {
        private readonly HttpClient _client;
        public CustomerViewController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("http://localhost:5047/api/");
        }
        public async Task<IActionResult> Index()
        {
            var response = await _client.GetAsync("Product");
            var json = await response.Content.ReadAsStringAsync();
            var list = JsonConvert.DeserializeObject<List<Product>>(json);


            return View(list);
        }
    }
}

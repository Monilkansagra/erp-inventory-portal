using Microsoft.AspNetCore.Mvc;
using API_CONSUME.Models;
using Newtonsoft.Json;

namespace API_CONSUME.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class CustomerAreaController : Controller
    {
        private readonly HttpClient _client;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CustomerAreaController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("http://localhost:5047/api/");
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<IActionResult> Index()
        {
            // Check if user is logged in
            var token = _httpContextAccessor.HttpContext?.Session?.GetString("JWTToken");
            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Index", "Login", new { area = "" });
            }

            // Add token to request headers
            _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            try
            {
                // Get products for customer view
                var response = await _client.GetAsync("Product");
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var products = JsonConvert.DeserializeObject<List<Product>>(json);
                    return View(products);
                }
            }
            catch (Exception)
            {
                // Handle error - redirect to login if token is invalid
                return RedirectToAction("Index", "Login", new { area = "" });
            }

            return View(new List<Product>());
        }

        public IActionResult Logout()
        {
            _httpContextAccessor.HttpContext?.Session?.Remove("JWTToken");
            _httpContextAccessor.HttpContext?.Session?.Remove("UserRole");
            return RedirectToAction("Index", "Login", new { area = "" });
        }
    }
}

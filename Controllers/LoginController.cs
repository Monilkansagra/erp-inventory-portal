using System.Text;
using API_CONSUME.Models;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;


namespace API_CONSUME.Controllers
{
    public class LoginController : Controller
    {
        private readonly HttpClient _client;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LoginController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("http://localhost:5047/"); // API base URL
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(API_CONSUME.Models.LoginRequest login)
        {
            var content = new StringContent(JsonConvert.SerializeObject(login), Encoding.UTF8, "application/json");
            var response = await _client.PostAsync("api/User/login", content);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Invalid credentials!";
                return View();
            }

            var json = await response.Content.ReadAsStringAsync();
            dynamic data = JsonConvert.DeserializeObject(json);

            string token = data.token;
            string userRole = data.user?.role ?? data.role ?? "Customer"; // Try different possible property names

            // ✅ Save token and role in session
            _httpContextAccessor.HttpContext.Session.SetString("JWTToken", token);
            _httpContextAccessor.HttpContext.Session.SetString("UserRole", userRole);

            // Role-based redirection
            if (userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("Index", "Dashboard"); // Admin goes to Dashboard
            }
            else
            {
                return RedirectToAction("Index", "CustomerArea", new { area = "Customer" }); // Customer goes to Customer Area
            }
        }

        public IActionResult Logout()
        {
            _httpContextAccessor.HttpContext.Session.Remove("JWTToken");
            _httpContextAccessor.HttpContext.Session.Remove("UserRole");
            return RedirectToAction("Index");
        }
    }
}

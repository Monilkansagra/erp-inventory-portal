using System.Text;
using API_CONSUME.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace API_CONSUME.Controllers
{
    public class RegisterController : Controller
    {
        private readonly HttpClient _httpClient;

        public RegisterController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("http://localhost:5047/api/"); // 🔹 API URL (change port if needed)
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(User user)
        {
            var json = JsonConvert.SerializeObject(user);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("User/register", content);

            if (response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Registration successful!";
                return RedirectToAction("Login", "Account");
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                ViewBag.Error = error;
                return View(user);
            }
        }
    }
}

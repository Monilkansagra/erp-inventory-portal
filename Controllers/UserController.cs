using API_CONSUME.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace API_CONSUME.Controllers
{
    public class UserController : Controller
    {
        private readonly HttpClient _client;
        private readonly IHttpContextAccessor _httpContextAccessor;

        // ✅ Constructor injection for HttpClient and IHttpContextAccessor
        public UserController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("http://localhost:5047/api/");
            _httpContextAccessor = httpContextAccessor;
        }

        // ✅ Adds JWT token from session to request headers
        private void AddJwtToken()
        {
            var token = _httpContextAccessor.HttpContext.Session.GetString("JWTToken");
            if (!string.IsNullOrEmpty(token))
            {
                _client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }

        // ✅ This is your pasted code
        public async Task<IActionResult> Index()
        {
            AddJwtToken();

            if (string.IsNullOrEmpty(_httpContextAccessor.HttpContext.Session.GetString("JWTToken")))
            {
                return RedirectToAction("Index", "Login");
            }

            var response = await _client.GetAsync("User");

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return RedirectToAction("Index", "Login");
            }

            var json = await response.Content.ReadAsStringAsync();
            var list = JsonConvert.DeserializeObject<List<User>>(json);

            return View(list);
        }

        // ✅ Displays list of users (only if token is valid)
        //public async Task<IActionResult> Index()
        //{
        //    try
        //    {
        //        AddJwtToken(); // 🔑 Add token before calling API

        //        var response = await _client.GetAsync("User");

        //        // 🔒 Redirect to login if unauthorized
        //        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        //        {
        //            return RedirectToAction("Login", "Login");
        //        }

        //        // ✅ Deserialize response into user list
        //        response.EnsureSuccessStatusCode();
        //        var json = await response.Content.ReadAsStringAsync();
        //        var list = JsonConvert.DeserializeObject<List<User>>(json);

        //        return View(list);
        //    }
        //    catch
        //    {
        //        TempData["Error"] = "Unable to load users.";
        //        return View(new List<User>());
        //    }
        //}

        // ⚠️ Similarly, AddEdit and Delete methods should call AddJwtToken() before API requests
        /*public async Task<IActionResult> UserList()
        {
            try
            {
                AddJwtToken(); // 🔑 Add token before calling API

                var response = await _client.GetAsync("User");

                // 🔒 Redirect to login if unauthorized
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return RedirectToAction("Index", "Login");
                }

                // ✅ Deserialize response into user list
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                var list = JsonConvert.DeserializeObject<List<User>>(json);

                return View(list);
            }
            catch
            {
                TempData["Error"] = "Unable to load users.";
                return View(new List<User>());
            }

            
        }*/

        #region User List With Pagination

        public async Task<IActionResult> UserList(int page = 1)
        {
            AddJwtToken(); // 🔑 Add token before calling API

            var response = await _client.GetAsync($"User?pageNumber={page}&pageSize=5");

            if (!response.IsSuccessStatusCode)
            {
                return Unauthorized();
            }

            var json = await response.Content.ReadAsStringAsync();

            var paginatedUsers = JsonConvert.DeserializeObject<PaginatedUserResponse>(json);

            return View(paginatedUsers);
        }

        #endregion
        // GET: Add or Edit User
        public async Task<IActionResult> AddEdit(int? id)
        {
            User user;
            AddJwtToken();
            if (id == null)
            {
                user = new User();
            }
            else
            {
                var response = await _client.GetAsync($"User/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    return NotFound();
                }

                var json = await response.Content.ReadAsStringAsync();
                user = JsonConvert.DeserializeObject<User>(json);
            }

            return View(user);
        }

        // POST: Add or Update User
        [HttpPost]
        public async Task<IActionResult> AddEdit(User user)
        {
            if (!ModelState.IsValid)
            {
                return View(user);
            }

            var content = new StringContent(JsonConvert.SerializeObject(user), Encoding.UTF8, "application/json");

            if (user.UserId > 0)
            {
                await _client.PutAsync($"User/{user.UserId}", content);
            }
            else
            {
                await _client.PostAsync("User", content);
            }

            return RedirectToAction("UserList");
        }

        // DELETE User
        public async Task<IActionResult> Delete(int id)
        {
            await _client.DeleteAsync($"User/{id}");
            return RedirectToAction("UserList");
        }

        public IActionResult UserProfile()
        {
            return View();
        }

    }
}
// ✅ AuthService is responsible for making API calls for authentication
//    It sends Username, Password, and Role to the API and returns the JSON response.
using Newtonsoft.Json;
using System.Text;

namespace Address_Consume.Service
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string?> AuthenticateUserAsync(string username, string password, string? role = null)
        {
            var requestData = new
            {
                UserName = username,
                Password = password,
                Role = role // ✅ Sending role if required
            };

            var content = new StringContent(JsonConvert.SerializeObject(requestData), Encoding.UTF8, "application/json");

            HttpResponseMessage response = await _httpClient.PostAsync("https://localhost:7093/api/User/login", content);

            if (response.IsSuccessStatusCode)
            {
                var info = await response.Content.ReadAsStringAsync();
                return info;
            }

            return null;
        }

    }
}

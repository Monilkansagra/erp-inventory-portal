using System.Text;
using API_CONSUME.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace API_CONSUME.Controllers
{
    public class CustomerController : Controller
    {
        private readonly HttpClient _client;

        public CustomerController(IHttpClientFactory httpClientFactory)

        {

            _client = httpClientFactory.CreateClient();

            _client.BaseAddress = new Uri("http://localhost:5047/api/");

        }

        public async Task<IActionResult> Index()

        {

            var response = await _client.GetAsync("Customer");

            var json = await response.Content.ReadAsStringAsync();

            var list = JsonConvert.DeserializeObject<List<Customer>>(json);

            return View(list);

        }

        public async Task<IActionResult> Delete(int id)
        {

            await _client.DeleteAsync($"Customer/{id}");

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> AddEdit(int? id)
        {

            Customer customer;

            if (id == null)
            {

                customer = new Customer();
            }
            else
            {

                var response = await _client.GetAsync($"Customer/{id}");

                if (!response.IsSuccessStatusCode)
                {
                    return NotFound(); // Or handle error accordingly
                }

                var json = await response.Content.ReadAsStringAsync();
                customer = JsonConvert.DeserializeObject<Customer>(json);
            }

            return View(customer);
        }


        [HttpPost]
        public async Task<IActionResult> AddEdit(Customer customer)
        {
            if (!ModelState.IsValid)
            {
                // Reload country list since it won't be preserved across postbacks
                //var countryResponse = await _client.GetAsync("State/dropdown");
                //var countryJson = await countryResponse.Content.ReadAsStringAsync();
                //state.CountryList = JsonConvert.DeserializeObject<List<CountryDropDownModel>>(countryJson);

                return View(customer); // Return view with validation errors
            }

            if (customer.CustomerId > 0)
            {
                // category.ModifiedDate = DateTime.Now;

                var content = new StringContent(JsonConvert.SerializeObject(customer), Encoding.UTF8, "application/json");
                await _client.PutAsync($"customer/{customer.CustomerId}", content);
            }
            else
            {
                //state.CreatedDate = DateTime.Now;

                var content = new StringContent(JsonConvert.SerializeObject(customer), Encoding.UTF8, "application/json");
                await _client.PostAsync("customer", content);

            }

            return RedirectToAction("Index");
        }


    }
}

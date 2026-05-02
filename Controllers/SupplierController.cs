using System.Text;
using API_CONSUME.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace API_CONSUME.Controllers
{
    public class SupplierController : Controller
    {
        private readonly HttpClient _client;

        public SupplierController(IHttpClientFactory httpClientFactory)

        {

            _client = httpClientFactory.CreateClient();

            _client.BaseAddress = new Uri("http://localhost:5047/api/");

        }

        public async Task<IActionResult> SupplierList()

        {

            var response = await _client.GetAsync("Supplier");

            var json = await response.Content.ReadAsStringAsync();

            var list = JsonConvert.DeserializeObject<List<Supplier>>(json);

            return View(list);

        }

        public async Task<IActionResult> Delete(int id)

        
        {

            await _client.DeleteAsync($"Supplier/{id}");

            return RedirectToAction("SupplierList");



        }

        public async Task<IActionResult> AddEdit(int? id)
        {
           
            Supplier supplier;

            if (id == null)
            {
                
                supplier = new Supplier();
            }
            else
            {
                
                var response = await _client.GetAsync($"Supplier/{id}");

                if (!response.IsSuccessStatusCode)
                {
                    return NotFound(); // Or handle error accordingly
                }

                var json = await response.Content.ReadAsStringAsync();
                supplier = JsonConvert.DeserializeObject<Supplier>(json);
            }

            return View(supplier); 
        }


        [HttpPost]
        public async Task<IActionResult> AddEdit(Supplier supplier)
        {
            if (!ModelState.IsValid)
            {
                // Reload country list since it won't be preserved across postbacks
                //var countryResponse = await _client.GetAsync("State/dropdown");
                //var countryJson = await countryResponse.Content.ReadAsStringAsync();
                //state.CountryList = JsonConvert.DeserializeObject<List<CountryDropDownModel>>(countryJson);

                return View(supplier); // Return view with validation errors
            }

            if (supplier.SupplierId > 0)
            {
                // category.ModifiedDate = DateTime.Now;

                var content = new StringContent(JsonConvert.SerializeObject(supplier), Encoding.UTF8, "application/json");
                await _client.PutAsync($"supplier/{supplier.SupplierId}", content);
            }
            else
            {
                //state.CreatedDate = DateTime.Now;

                var content = new StringContent(JsonConvert.SerializeObject(supplier), Encoding.UTF8, "application/json");
                await _client.PostAsync("supplier", content);
            }

            return RedirectToAction("SupplierList");
        }

    }
}

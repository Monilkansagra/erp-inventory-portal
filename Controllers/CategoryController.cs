using System.Text;
using API_CONSUME.Models;

using Microsoft.AspNetCore.Mvc;

using Newtonsoft.Json;



namespace Consume_API.Controllers

{

    public class CategoryController : Controller

    {

        private readonly HttpClient _client;

        public CategoryController(IHttpClientFactory httpClientFactory)

        {

            _client = httpClientFactory.CreateClient();

            _client.BaseAddress = new Uri("http://localhost:5047/api/");

        }

        public async Task<IActionResult> Index()

        {

            var response = await _client.GetAsync("Category");

            var json = await response.Content.ReadAsStringAsync();

            var list = JsonConvert.DeserializeObject<List<Category>>(json);

            return View(list);

        }

        public async Task<IActionResult> Delete(int id)

        {

            await _client.DeleteAsync($"Category/{id}");

            return RedirectToAction("Index");



        }

        public async Task<IActionResult> AddEdit(int? CategoryId)
        {
            // Prepare a category object
            Category category;

            if (CategoryId == null)
            {
                // Create a new category for "Add"
                category = new Category();
            }
            else
            {
                // Fetch the category by ID for "Edit"
                var response = await _client.GetAsync($"Category/{CategoryId}");

                if (!response.IsSuccessStatusCode)
                {
                    return NotFound(); // Or handle error accordingly
                }

                var json = await response.Content.ReadAsStringAsync();
                category = JsonConvert.DeserializeObject<Category>(json);
            }

            return View(category); // Pass category to the view
        }


        [HttpPost]
        public async Task<IActionResult> AddEdit(Category category)
        {
            if (!ModelState.IsValid)
            {
                // Reload country list since it won't be preserved across postbacks
                //var countryResponse = await _client.GetAsync("State/dropdown");
                //var countryJson = await countryResponse.Content.ReadAsStringAsync();
                //state.CountryList = JsonConvert.DeserializeObject<List<CountryDropDownModel>>(countryJson);

                return View(category); // Return view with validation errors
            }

            if (category.CategoryId > 0)
            {
                // category.ModifiedDate = DateTime.Now;

                var content = new StringContent(JsonConvert.SerializeObject(category), Encoding.UTF8, "application/json");
                await _client.PutAsync($"category/{category.CategoryId}", content);
            }
            else
            {
                //state.CreatedDate = DateTime.Now;

                var content = new StringContent(JsonConvert.SerializeObject(category), Encoding.UTF8, "application/json");
                await _client.PostAsync("category", content);
            }

            return RedirectToAction("Index");
        }



    }

}
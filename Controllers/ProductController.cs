using System.Text;
using API_CONSUME.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace API_CONSUME.Controllers
{
    public class ProductController : Controller
    {
        private readonly HttpClient _client;

        public ProductController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("http://localhost:5047/api/");
        }

        // ✅ Show All Products
        public async Task<IActionResult> Index()
        {
            var response = await _client.GetAsync("Product");
            var json = await response.Content.ReadAsStringAsync();
            var list = JsonConvert.DeserializeObject<List<Product>>(json);


            return View(list);
        }

        // ✅ Delete Product
        public async Task<IActionResult> Delete(int id)
        {
            await _client.DeleteAsync($"Product/{id}");
            return RedirectToAction("Index");
        }

        // ✅ Add/Edit Product (GET)
        public async Task<IActionResult> AddEdit(int? id)
        {
            var product = new Product();

            if (id.HasValue)
            {
                var response = await _client.GetAsync($"Product/{id.Value}");
                if (!response.IsSuccessStatusCode)
                {
                    return NotFound();
                }

                var json = await response.Content.ReadAsStringAsync();
                product = JsonConvert.DeserializeObject<Product>(json);
            }

            await LoadCategoryDropdown(product.CategoryId);
            return View(product);
        }

        // ✅ Add/Edit Product (POST)
       
        [HttpPost]
        public async Task<IActionResult> AddEdit(Product product, IFormFile? file)
        {
            if (!ModelState.IsValid)
            {
                await LoadCategoryDropdown(product.CategoryId);
                return View(product);
            }

            using var formData = new MultipartFormDataContent();

            // Always send all product properties
            formData.Add(new StringContent(product.ProductId.ToString()), "ProductId");
            formData.Add(new StringContent(product.Name ?? ""), "Name");
            formData.Add(new StringContent(product.ProductCode ?? ""), "ProductCode");
            formData.Add(new StringContent(product.Description ?? ""), "Description");
            formData.Add(new StringContent(product.UnitPrice.ToString()), "UnitPrice");
            formData.Add(new StringContent(product.CurrentStock?.ToString() ?? "0"), "CurrentStock");
            formData.Add(new StringContent(product.MinimumStock?.ToString() ?? "0"), "MinimumStock");
            formData.Add(new StringContent(product.CategoryId?.ToString() ?? ""), "CategoryId");

            // ✅ File handling
            if (file != null && file.Length > 0)
            {
                var stream = file.OpenReadStream();
                var fileContent = new StreamContent(stream);
                formData.Add(fileContent, "ProductImage", file.FileName);
            }

            HttpResponseMessage response;

            if (product.ProductId > 0)
            {
                // Update (PUT must also accept [FromForm] in your API if you want to allow file updates later)
                response = await _client.PutAsync($"Product/{product.ProductId}", formData);
            }
            else
            {
                // Insert
                response = await _client.PostAsync("Product", formData);
            }

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Something went wrong while saving product.");
                await LoadCategoryDropdown(product.CategoryId);
                return View(product);
            }

            return RedirectToAction("Index");
        }


        // ✅ Helper to load categories into dropdown
        private async Task LoadCategoryDropdown(int? selectedId = null)
        {
            var categoryResponse = await _client.GetAsync("Category");
            var categoryList = new List<Category>();

            if (categoryResponse.IsSuccessStatusCode)
            {
                var categoryJson = await categoryResponse.Content.ReadAsStringAsync();
                categoryList = JsonConvert.DeserializeObject<List<Category>>(categoryJson) ?? new List<Category>();
            }

            ViewBag.CategoryList = new SelectList(categoryList, "CategoryId", "Name", selectedId);
        }
    }
}

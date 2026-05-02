using System.Text;
using API_CONSUME.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;

namespace API_CONSUME.Controllers
{
    public class StockTransactionController : Controller
    {
        private readonly HttpClient _client;

        public StockTransactionController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("http://localhost:5047/api/");
        }

        // 🔹 List
        public async Task<IActionResult> StockTransactionList()
        {
            var response = await _client.GetAsync("StockTransaction");
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", "Failed to load transactions from API.");
                return View(new List<StockTransaction>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var list = JsonConvert.DeserializeObject<List<StockTransaction>>(json) ?? new List<StockTransaction>();

            return View(list);
        }

        // 🔹 Delete
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _client.DeleteAsync($"StockTransaction/{id}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["Error"] = "Failed to delete transaction.";
            }
            return RedirectToAction("StockTransactionList");
        }

        // 🔹 Add / Edit (GET)
        public async Task<IActionResult> AddEdit(int? id)
        {
            StockTransaction stockTransaction;

            if (id == null)
            {
                stockTransaction = new StockTransaction();
            }
            else
            {
                var response = await _client.GetAsync($"StockTransaction/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    return NotFound();
                }

                var json = await response.Content.ReadAsStringAsync();
                stockTransaction = JsonConvert.DeserializeObject<StockTransaction>(json) ?? new StockTransaction();
            }

            await LoadProductDropdown(stockTransaction.ProductId);
            return View(stockTransaction);
        }

        // 🔹 Add / Edit (POST)
        [HttpPost]
        public async Task<IActionResult> AddEdit(StockTransaction stockTransaction)
        {
            if (!ModelState.IsValid)
            {
                await LoadProductDropdown(stockTransaction.ProductId);
                return View(stockTransaction);
            }

            var jsonData = JsonConvert.SerializeObject(stockTransaction);
            var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

            HttpResponseMessage response;
            if (stockTransaction.TransactionId > 0)
            {
                // Update
                response = await _client.PutAsync($"StockTransaction/{stockTransaction.TransactionId}", content);
            }
            else
            {
                // Insert
                response = await _client.PostAsync("StockTransaction", content);
            }

            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError("", $"API Error: {response.StatusCode}");
                await LoadProductDropdown(stockTransaction.ProductId);
                return View(stockTransaction);
            }

            return RedirectToAction("StockTransactionList");
        }

        private async Task LoadProductDropdown(int? selectedId = null)
        {
            // Call the dropdown API
            var productResponse = await _client.GetAsync("StockTransaction/dropdown");

            var productList = new List<Product>();

            if (productResponse.IsSuccessStatusCode)
            {
                var productJson = await productResponse.Content.ReadAsStringAsync();
                productList = JsonConvert.DeserializeObject<List<Product>>(productJson)
                              ?? new List<Product>();
            }

            ViewBag.productList = new SelectList(productList, "ProductId", "Name", selectedId);
        }

    }
}

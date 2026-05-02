using System.Text;
using API_CONSUME.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;

namespace API_CONSUME.Controllers
{
    public class SalesOrderController : Controller
    {
        private readonly HttpClient _client;

        public SalesOrderController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("http://localhost:5047/api/");
        }

        // 🔹 List
        public async Task<IActionResult> SalesOrderList()
        {
            var response = await _client.GetAsync("SalesOrder");
            var json = await response.Content.ReadAsStringAsync();
            var list = JsonConvert.DeserializeObject<List<SalesOrder>>(json);
            return View(list);
        }

        // 🔹 Delete
        public async Task<IActionResult> Delete(int id)
        {
            await _client.DeleteAsync($"SalesOrder/{id}");
            return RedirectToAction("SalesOrderList");
        }

        // 🔹 Add / Edit (GET)
        public async Task<IActionResult> AddEdit(int? id)
        {
            SalesOrder salesOrder;

            if (id == null)
            {
                salesOrder = new SalesOrder();
            }
            else
            {
                var response = await _client.GetAsync($"SalesOrder/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    return NotFound();
                }

                var json = await response.Content.ReadAsStringAsync();
                salesOrder = JsonConvert.DeserializeObject<SalesOrder>(json);
            }

            // ✅ Load Customer dropdown
            await LoadCustomerDropdown(salesOrder.CustomerId);

            return View(salesOrder);
        }

        // 🔹 Add / Edit (POST)
        [HttpPost]
        public async Task<IActionResult> AddEdit(SalesOrder salesOrder)
        {
            if (!ModelState.IsValid)
            {
                await LoadCustomerDropdown(salesOrder.CustomerId);
                return View(salesOrder);
            }

            var content = new StringContent(JsonConvert.SerializeObject(salesOrder), Encoding.UTF8, "application/json");

            HttpResponseMessage response;
            if (salesOrder.SalesOrderId == 0)
            {
                // Insert
                response = await _client.PostAsync("SalesOrder", content);
            }
            else
            {
                // Update
                response = await _client.PutAsync($"SalesOrder/{salesOrder.SalesOrderId}", content);
            }

            if (!response.IsSuccessStatusCode)
            {
                var errorMsg = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", $"API Error: {response.StatusCode} - {errorMsg}");
                await LoadCustomerDropdown(salesOrder.CustomerId);
                return View(salesOrder);
            }

            return RedirectToAction("SalesOrderList");
        }

        // 🔹 Load Customer dropdown
        private async Task LoadCustomerDropdown(int? selectedId = null)
        {
            var customerResponse = await _client.GetAsync("SalesOrder/dropdown");

            var customerList = new List<Customer>();

            if (customerResponse.IsSuccessStatusCode)
            {
                var customerJson = await customerResponse.Content.ReadAsStringAsync();
                customerList = JsonConvert.DeserializeObject<List<Customer>>(customerJson) ?? new List<Customer>();
            }

            ViewBag.customerList = new SelectList(customerList, "CustomerId", "Name", selectedId);
        }
    }
}

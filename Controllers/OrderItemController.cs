using System.Text;
using API_CONSUME.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;

namespace API_CONSUME.Controllers
{
    public class OrderItemController : Controller
    {
        private readonly HttpClient _client;

        public OrderItemController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("http://localhost:5047/api/");
        }

        // 🔹 List of OrderItems
        public async Task<IActionResult> OrderItemList()
        {
            var response = await _client.GetAsync("OrderItem");
            var json = await response.Content.ReadAsStringAsync();
            var list = JsonConvert.DeserializeObject<List<OrderItem>>(json) ?? new List<OrderItem>();
            return View(list);
        }

        // 🔹 Delete
        public async Task<IActionResult> Delete(int id)
        {
            await _client.DeleteAsync($"OrderItem/{id}");
            return RedirectToAction("OrderItemList");
        }

        // 🔹 Add/Edit (GET)
        public async Task<IActionResult> AddEdit(int? id)
        {
            OrderItem orderItem;

            if (id == null)
            {
                orderItem = new OrderItem();
            }
            else
            {
                var response = await _client.GetAsync($"OrderItem/{id}");
                if (!response.IsSuccessStatusCode)
                    return NotFound();

                var json = await response.Content.ReadAsStringAsync();
                orderItem = JsonConvert.DeserializeObject<OrderItem>(json) ?? new OrderItem();
            }

            // Load only Product dropdown
            await LoadProductDropdown(orderItem.ProductId);
            await LoadPurchaseOrderDropdown(orderItem.PurchaseOrderId);
            await LoadSalesOrderDropdown(orderItem.SalesOrderId);
            return View(orderItem);
        }

        // 🔹 Add/Edit (POST)
        [HttpPost]
        public async Task<IActionResult> AddEdit(OrderItem orderItem)
        {
            if (!ModelState.IsValid)
            {
                await LoadProductDropdown(orderItem.ProductId);
                await LoadPurchaseOrderDropdown(orderItem.PurchaseOrderId);
                await LoadSalesOrderDropdown(orderItem.SalesOrderId);
                return View(orderItem);
            }

            var content = new StringContent(JsonConvert.SerializeObject(orderItem), Encoding.UTF8, "application/json");

            if (orderItem.OrderItemId > 0)
            {
                await _client.PutAsync($"OrderItem/{orderItem.OrderItemId}", content);
            }
            else
            {
                await _client.PostAsync("OrderItem", content);
            }

            return RedirectToAction("OrderItemList");
        }

        // 🔹 Load Product dropdown
        private async Task LoadProductDropdown(int? selectedId = null)
        {
            var response = await _client.GetAsync("OrderItem/dropdown/product");
            var productList = new List<Product>();

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                productList = JsonConvert.DeserializeObject<List<Product>>(json) ?? new List<Product>();
            }

            ViewBag.ProductList = new SelectList(productList, "ProductId", "Name", selectedId);
        }
        // 🔹 Load PurchaseOrder dropdown
        private async Task LoadPurchaseOrderDropdown(int? selectedId = null)
        {
            var response = await _client.GetAsync("OrderItem/dropdown/purchaseorder");
            var poList = new List<PurchaseOrder>();

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                poList = JsonConvert.DeserializeObject<List<PurchaseOrder>>(json) ?? new List<PurchaseOrder>();
            }

            ViewBag.PurchaseOrderList = new SelectList(poList, "PurchaseOrderId", "PurchaseOrderId", selectedId);
        }
        private async Task LoadSalesOrderDropdown(int? selectedId = null)
        {
            var response = await _client.GetAsync("OrderItem/dropdown/salesorder");
            var soList = new List<SalesOrder>();

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                soList = JsonConvert.DeserializeObject<List<SalesOrder>>(json) ?? new List<SalesOrder>();
            }

            ViewBag.SalesOrderList = new SelectList(soList, "SalesOrderId", "SalesOrderId", selectedId);
        }

    }
}

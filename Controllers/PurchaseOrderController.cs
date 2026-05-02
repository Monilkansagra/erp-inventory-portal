using System.Text;
using API_CONSUME.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;

namespace API_CONSUME.Controllers
{
    public class PurchaseOrderController : Controller
    {
        private readonly HttpClient _client;   // ✅ only one declaration

        public PurchaseOrderController(IHttpClientFactory httpClientFactory)
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("http://localhost:5047/api/");
        }

        // 🔹 List
        public async Task<IActionResult> PurchaseOrderList()
        {
            var response = await _client.GetAsync("PurchaseOrder");
            var json = await response.Content.ReadAsStringAsync();
            var list = JsonConvert.DeserializeObject<List<PurchaseOrder>>(json);
            return View(list);
        }

        // 🔹 Delete
        public async Task<IActionResult> Delete(int id)
        {
            await _client.DeleteAsync($"PurchaseOrder/{id}");
            return RedirectToAction("PurchaseOrderList");
        }

        // 🔹 Add / Edit (GET)
        public async Task<IActionResult> AddEdit(int? id)
        {
            PurchaseOrder purchaseOrder;

            if (id == null)
            {
                purchaseOrder = new PurchaseOrder();
            }
            else
            {
                var response = await _client.GetAsync($"PurchaseOrder/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    return NotFound();
                }

                var json = await response.Content.ReadAsStringAsync();
                purchaseOrder = JsonConvert.DeserializeObject<PurchaseOrder>(json);
            }

            // ✅ Load Supplier dropdown
            await LoadSupplierDropdown(purchaseOrder.SupplierId);

            return View(purchaseOrder);
        }

        // 🔹 Add / Edit (POST)
        [HttpPost]
        public async Task<IActionResult> AddEdit(PurchaseOrder purchaseOrder)
        {
            if (!ModelState.IsValid)
            {
                await LoadSupplierDropdown(purchaseOrder.SupplierId);
                return View(purchaseOrder);
            }

            var content = new StringContent(JsonConvert.SerializeObject(purchaseOrder), Encoding.UTF8, "application/json");

            if (purchaseOrder.PurchaseOrderId > 0)
            {
                await _client.PutAsync($"PurchaseOrder/{purchaseOrder.PurchaseOrderId}", content);
            }
            else
            {
                await _client.PostAsync("PurchaseOrder", content);
            }

            return RedirectToAction("PurchaseOrderList");
        }

        // 🔹 Supplier dropdown method
        private async Task LoadSupplierDropdown(int? selectedId = null)
        {
            var supplierResponse = await _client.GetAsync("PurchaseOrder/dropdown");

            var supplierList = new List<Supplier>();

            if (supplierResponse.IsSuccessStatusCode)
            {
                var supplierJson = await supplierResponse.Content.ReadAsStringAsync();
                supplierList = JsonConvert.DeserializeObject<List<Supplier>>(supplierJson) ?? new List<Supplier>();
            }

            ViewBag.supplierList = new SelectList(supplierList, "SupplierId", "Name", selectedId);
        }
    }
}

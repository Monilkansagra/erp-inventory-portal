using API_CONSUME.Models;
using Inventory_Management.Models;
using Microsoft.AspNetCore.Mvc;

namespace API_CONSUME.Controllers
{
    public class DashboardController : Controller
    {
        private readonly InventoryManagementContext _context;

        public DashboardController(InventoryManagementContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var model = new DashboardViewModel
            {
                // 1. Total products
                TotalProducts = _context.Products.Count(),

                // 2. New users in last 30 days
                NewUsers = _context.Users
                                   .Count(u => u.CreatedDate.HasValue &&
                                               u.CreatedDate.Value >= DateTime.Now.AddDays(-30)),

                // 3. Total sales orders
                TotalSales = _context.SalesOrders.Count(),

                // 4. Performance = % of positive stock transactions
                Performance = _context.StockTransactions.Any()
                    ? Math.Round((_context.StockTransactions.Count(st => st.QuantityChange > 0) * 100.0) /
                                  _context.StockTransactions.Count(), 2)
                    : 0
            };

            // ✅ Chart 1: Monthly Sales (last 6 months)
            model.SalesValue = _context.SalesOrders
                .Where(s => s.OrderDate.HasValue)
                .GroupBy(s => new { s.OrderDate.Value.Year, s.OrderDate.Value.Month })
                .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                .Select(g => new ChartData
                {
                    Label = g.Key.Month + "/" + g.Key.Year,
                    Value = (double)g.Sum(x => x.TotalAmount ?? 0)
                })
                .Take(6)
                .ToList();

            // ✅ Chart 2: Monthly Orders Count (last 6 months)
            model.TotalOrders = _context.SalesOrders
                .Where(s => s.OrderDate.HasValue)
                .GroupBy(s => new { s.OrderDate.Value.Year, s.OrderDate.Value.Month })
                .OrderBy(g => g.Key.Year).ThenBy(g => g.Key.Month)
                .Select(g => new ChartData
                {
                    Label = g.Key.Month + "/" + g.Key.Year,
                    Value = g.Count()
                })
                .Take(6)
                .ToList();

            return View(model);
        }
    }
}

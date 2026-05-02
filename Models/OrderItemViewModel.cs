using Microsoft.AspNetCore.Mvc.Rendering;

namespace API_CONSUME.Models
{
    public class OrderItemViewModel
    {
        public OrderItem OrderItem { get; set; }

        public IEnumerable<SelectListItem> ProductList { get; set; }
        public IEnumerable<SelectListItem> PurchaseOrderList { get; set; }
        public IEnumerable<SelectListItem> SalesOrderList { get; set; }
    }
}

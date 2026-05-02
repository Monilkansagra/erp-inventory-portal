using Microsoft.AspNetCore.Mvc.Rendering;

namespace API_CONSUME.Models
{
    public class OrderItem
    {

        public int OrderItemId { get; set; }

        public int? ProductId { get; set; }

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }

        public int? PurchaseOrderId { get; set; }

        public int? SalesOrderId { get; set; }

       

    }
}

namespace API_CONSUME.Models
{
    public class PurchaseOrder
    {
        public int PurchaseOrderId { get; set; }

        public int? SupplierId { get; set; }

        public DateTime? OrderDate { get; set; }

        public decimal? TotalAmount { get; set; }
    }
}

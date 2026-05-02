namespace API_CONSUME.Models
{
    public class SalesOrder
    {
        public int SalesOrderId { get; set; }

        public int? CustomerId { get; set; }

        public DateTime? OrderDate { get; set; }

        public decimal? TotalAmount { get; set; }
    }
}

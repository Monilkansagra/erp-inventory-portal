using System.ComponentModel.DataAnnotations;

namespace API_CONSUME.Models
{
    public class StockTransaction
    {
        [Key]
        public int TransactionId { get; set; }

        public int? ProductId { get; set; }

        public int QuantityChange { get; set; }

        public string? TransactionType { get; set; }

        public int? ReferenceId { get; set; }
        public DateTime? TransactionDate { get; set; }

        public List<Product>? Products { get; set; }
    }
}

namespace API_CONSUME.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        public string Name { get; set; } = null!;

        public string ProductCode { get; set; } = null!;

        public string? Description { get; set; }

        public decimal UnitPrice { get; set; }

        public int? CurrentStock { get; set; }

        public int? MinimumStock { get; set; }

        public int? CategoryId { get; set; }

        public string? ProductImage { get; set; }

        public List<Category>? Categories { get; set; }

    }
}

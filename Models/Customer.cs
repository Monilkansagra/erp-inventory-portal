namespace API_CONSUME.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }

        public string Name { get; set; } = null!;

        public string? ContactEmail { get; set; }

        public string? Phone { get; set; }

        public string? Address { get; set; }
    }
}

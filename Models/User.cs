namespace API_CONSUME.Models
{
    public class User
    {
        public int UserId { get; set; }

        public string Username { get; set; } = null!;

        public string PasswordHash { get; set; } = null!;

        public string? FullName { get; set; }

        public string? Email { get; set; }

        public string Role { get; set; } = null!;

        public DateTime? CreatedDate { get; set; }

        public bool? IsActive { get; set; }

    }
}

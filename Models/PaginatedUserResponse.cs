namespace API_CONSUME.Models
{
    public class PaginatedUserResponse
    {

        public int TotalRecords { get; set; }
        public int PageSize { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public List<User> Users { get; set; }

    }
}

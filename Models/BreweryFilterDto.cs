namespace BreweryApi.Models
{
    public class BreweryFilterDto
    {
        public string? Name { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }
        public string? Type { get; set; }
        public string? SortBy { get; set; }  // name | city | phone
        public int PerPage { get; set; } = 10;  // default
        public int Page { get; set; } = 1;
    }
}

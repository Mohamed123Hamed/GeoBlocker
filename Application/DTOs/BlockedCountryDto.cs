namespace Application.DTOs
{
    public class BlockedCountryDto
    {
        public int Id { get; set; }
        public string CountryName { get; set; }
        public string CountryCode { get; set; }
        public string? Reason { get; set; }
        public DateTime BlockedDate { get; set; }
    }
}

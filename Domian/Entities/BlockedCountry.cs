namespace Domain.Entities
{
    public class BlockedCountry
    {
        public int Id { get; set; }
        public string CountryName { get; private set; }
        public string CountryCode { get; private set; }
        public string Reason { get; private set; }
        public DateTime BlockedDate { get; private set; }

        public BlockedCountry(string countryName, string countryCode, string reason)
        {
            CountryName = countryName;
            CountryCode = countryCode;
            Reason = reason;
            BlockedDate = DateTime.UtcNow;
        }
    }
}

namespace Domain.Entities
{
    public class BlockedAttemptLog
    {
        public int Id { get; private set; }
        public string IPAddress { get; private set; }
        public string CountryCode { get; private set; }
        public DateTime AttemptDate { get; private set; }

        private BlockedAttemptLog() { }

        public BlockedAttemptLog(string ipAddress, string countryCode)
        {
            IPAddress = ipAddress;
            CountryCode = countryCode;
            AttemptDate = DateTime.UtcNow;
        }
    }
}

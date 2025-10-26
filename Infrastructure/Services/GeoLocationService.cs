using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;

namespace Infrastructure.Services
{
    public class GeoLocationService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _baseUrl;

        public GeoLocationService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _baseUrl = configuration["GeoLocation:BaseUrl"] ?? "https://ipapi.co";
            _apiKey = configuration["GeoLocation:ApiKey"];
        }

        public async Task<(string CountryCode, string CountryName)> GetCountryFromIpAsync(string ipAddress)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(ipAddress))
                    throw new ArgumentException("Invalid IP address");

                var url = string.IsNullOrEmpty(_apiKey)
                    ? $"{_baseUrl}/{ipAddress}/json/"
                    : $"{_baseUrl}/{ipAddress}/json/?key={_apiKey}";

                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Geo API returned: {response.StatusCode}");
                    return ("Unknown", "Unknown");
                }

                var jsonString = await response.Content.ReadAsStringAsync();
                var json = JObject.Parse(jsonString);

                string countryCode = json["country_code"]?.ToString() ?? "Unknown";
                string countryName = json["country_name"]?.ToString() ?? "Unknown";

                return (countryCode, countryName);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GeoLocationService error: {ex.Message}");
                return ("Unknown", "Unknown");
            }
        }
    }
}

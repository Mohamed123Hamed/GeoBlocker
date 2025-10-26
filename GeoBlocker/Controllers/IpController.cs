using Infrastructure.Background;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    public class IpController : BaseController
    {
        private readonly GeoLocationService _geoService;
        private readonly ILogger<IpController> _logger;

        public IpController(GeoLocationService geoService, ILogger<IpController> logger)
        {
            _geoService = geoService;
            _logger = logger;
        }

        [HttpGet("lookup")]
        public async Task<IActionResult> Lookup([FromQuery] string? ipAddress = null)
        {
            var ip = ipAddress ?? HttpContext.Connection.RemoteIpAddress?.ToString();

            if (string.IsNullOrWhiteSpace(ip))
                return BadRequest("Unable to determine IP address.");

            var result = await _geoService.GetCountryFromIpAsync(ip);
            return Ok(new
            {
                IP = ip,
                result.CountryName,
                result.CountryCode
            });
        }

        [HttpGet("check-block")]
        public async Task<IActionResult> CheckBlock()
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();

            if (string.IsNullOrEmpty(ip))
                return BadRequest("IP not found");

            var result = await _geoService.GetCountryFromIpAsync(ip);
            bool isBlocked = TempBlockCleanupService.IsTemporarilyBlocked(result.CountryCode);

            return Ok(new
            {
                ip,
                result.CountryCode,
                result.CountryName,
                IsBlocked = isBlocked
            });
        }
    }
}

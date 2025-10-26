using System.Collections.Concurrent;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Background
{
    public class TempBlockCleanupService : BackgroundService
    {
        private readonly ILogger<TempBlockCleanupService> _logger;
        private static readonly ConcurrentDictionary<string, DateTime> _tempBlocks = new();

        public static void AddTempBlock(string countryCode, DateTime expiry)
        {
            _tempBlocks[countryCode] = expiry;
        }

        public static bool IsTemporarilyBlocked(string countryCode)
        {
            if (_tempBlocks.TryGetValue(countryCode, out var expiry))
            {
                if (DateTime.UtcNow < expiry)
                    return true;

                _tempBlocks.TryRemove(countryCode, out _);
            }
            return false;
        }

        public TempBlockCleanupService(ILogger<TempBlockCleanupService> logger)
        {
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                foreach (var kvp in _tempBlocks)
                {
                    if (DateTime.UtcNow >= kvp.Value)
                    {
                        _tempBlocks.TryRemove(kvp.Key, out _);
                        _logger.LogInformation($"Temporary block expired for country: {kvp.Key}");
                    }
                }

                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }
    }
}

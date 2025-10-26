using Application.Interfaces;
using Domain.Entities;
using System.Collections.Concurrent;

namespace Infrastructure.Repositories
{
    public class InMemoryBlockedCountryRepository : IBlockedCountryRepository
    {
        private static readonly ConcurrentDictionary<int, BlockedCountry> _blockedCountries = new();
        private static int _idCounter = 1;

        public Task<IEnumerable<BlockedCountry>> GetAllAsync()
        {
            return Task.FromResult(_blockedCountries.Values.AsEnumerable());
        }

        public Task<BlockedCountry?> GetByIdAsync(int id)
        {
            _blockedCountries.TryGetValue(id, out var country);
            return Task.FromResult(country);
        }

        public Task AddAsync(BlockedCountry country)
        {
            country.Id = Interlocked.Increment(ref _idCounter);
            _blockedCountries.TryAdd(country.Id, country);
            return Task.CompletedTask;
        }


        public Task DeleteAsync(int id)
        {
            _blockedCountries.TryRemove(id, out _);
            return Task.CompletedTask;
        }

        public Task<bool> IsCountryBlockedAsync(string countryCode)
        {
            var blocked = _blockedCountries.Values.Any(c =>
                c.CountryCode.Equals(countryCode, StringComparison.OrdinalIgnoreCase));

            return Task.FromResult(blocked);
        }
    }
}

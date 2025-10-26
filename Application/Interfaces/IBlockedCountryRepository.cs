using Domain.Entities;

namespace Application.Interfaces
{
    public interface IBlockedCountryRepository
    {
        Task<IEnumerable<BlockedCountry>> GetAllAsync();
        Task<BlockedCountry?> GetByIdAsync(int id);
        Task AddAsync(BlockedCountry country);
        Task DeleteAsync(int id);
        Task<bool> IsCountryBlockedAsync(string countryCode);
    }
}

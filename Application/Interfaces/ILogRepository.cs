using Domain.Entities;

namespace Application.Interfaces
{
    public interface ILogRepository
    {
        Task<IEnumerable<BlockedAttemptLog>> GetAllLogsAsync();
        Task AddLogAsync(BlockedAttemptLog log);
    }
}

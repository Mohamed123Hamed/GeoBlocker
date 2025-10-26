using Application.Interfaces;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public class InMemoryLogRepository : ILogRepository
    {
        private static readonly List<BlockedAttemptLog> _logs = new();
        private static readonly object _lock = new();

        public Task<IEnumerable<BlockedAttemptLog>> GetAllLogsAsync()
        {
            lock (_lock)
            {
                return Task.FromResult(_logs.AsEnumerable());
            }
        }

        public Task AddLogAsync(BlockedAttemptLog log)
        {
            lock (_lock)
            {
                _logs.Add(log);
            }
            return Task.CompletedTask;
        }
    }
}

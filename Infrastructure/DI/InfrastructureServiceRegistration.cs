using Application.Interfaces;
using Infrastructure.Background;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.DI
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddSingleton<IBlockedCountryRepository, InMemoryBlockedCountryRepository>();
            services.AddSingleton<ILogRepository, InMemoryLogRepository>();
            services.AddHttpClient<GeoLocationService>();
            services.AddHostedService<TempBlockCleanupService>();
            return services;
        }
    }
}

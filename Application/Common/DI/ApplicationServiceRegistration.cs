using System.Reflection;
using Application.Features.BlockedCountries.Commands.AddBlockedCountry;
using Application.Features.BlockedCountries.Commands.DeleteBlockedCountry;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Common.DI
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddMediatR(cfg =>
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            services.AddScoped<IValidator<AddBlockedCountryCommand>, AddBlockedCountryValidator>();
            services.AddScoped<IValidator<DeleteBlockedCountryCommand>, DeleteBlockedCountryValidator>();

            return services;
        }
    }
}

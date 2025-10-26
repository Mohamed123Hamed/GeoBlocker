using Microsoft.OpenApi.Models;

namespace API.Extensions
{
    public static class SwaggerConfig
    {
        public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Blocked Country API",
                    Version = "v1",
                    Description = "API to manage blocked countries and IP validation"
                });
            });

            return services;
        }
    }
}

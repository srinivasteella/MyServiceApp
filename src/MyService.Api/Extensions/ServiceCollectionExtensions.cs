using MyService.Api.Services;

namespace MyService.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddMyServiceServices(this IServiceCollection services)
        {
            // Register services
            services.AddScoped<IProductService, ProductService>();
            
            // Add CORS
            services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            return services;
        }
    }
}
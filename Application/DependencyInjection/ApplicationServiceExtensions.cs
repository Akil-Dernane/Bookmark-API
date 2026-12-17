using Application.Features.Collections.CreateCollection;
using Microsoft.Extensions.DependencyInjection;
namespace Application.DependencyInjection
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<CreateCollectionHandler>();
            services.AddScoped<CreateCollectionValidator>();

            return services;
        }
    }
}

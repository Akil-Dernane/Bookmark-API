using Application.Features.Collections.CreateCollection;
using Application.Features.Collections.GetCollection;
using Application.Features.Collections.ListCollections;
using Microsoft.Extensions.DependencyInjection;
namespace Application.DependencyInjection
{
    public static class ApplicationServiceExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<CreateCollectionHandler>();
            services.AddScoped<CreateCollectionValidator>();


            services.AddScoped<GetCollectionHandler>();
            services.AddScoped<ListCollectionsHandler>();

            return services;
        }
    }
}

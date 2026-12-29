
using Application.Abstractions.Persistence;
using Application.Abstractions.Queries;
using Application.Abstractions.Time;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Queries;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Time;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.DependencyInjection
{
    public static class InfrastructureServiceExtensions
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Default");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Connection string 'Default' is missing or empty. Configure it before starting the application.");
            }

            services.AddDbContext<BookmarkDbContext>(options =>
                options.UseNpgsql(connectionString));


            services.AddSingleton<IClock, SystemClock>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<ICollectionRepository, CollectionRepository>();
            services.AddScoped<ICollectionQueries, CollectionQueries>();

            services.AddScoped<IBookmarkRepository, BookmarkRepository>();
            services.AddScoped<IBookmarkQueries, BookmarkQueries>();

            return services;
        }
    }
}

using API.Common.Exceptions;
using System.Net;
using Microsoft.AspNetCore.HttpOverrides;

namespace API.DependencyInjection
{
    public static class ApiServiceExtensions
    {
        public static IServiceCollection AddApi(
            this IServiceCollection services,
             IConfiguration configuration)
        {
            services.AddHealthChecks()
            .AddNpgSql(
                configuration.GetConnectionString("Default")!);

            services.AddProblemDetails();

            services.AddExceptionHandler<GlobalExceptionHandler>();

            services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders =
                    ForwardedHeaders.XForwardedFor |
                    ForwardedHeaders.XForwardedProto |
                    ForwardedHeaders.XForwardedHost;

                options.KnownProxies.Add(IPAddress.Parse("172.30.0.2"));
            });

            return services;
        }
    }
}

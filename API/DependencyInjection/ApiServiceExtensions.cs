using API.Common.Exceptions;

namespace API.DependencyInjection
{
    public static class ApiServiceExtensions
    {
        public static IServiceCollection AddApi(this IServiceCollection services)
        {
            services.AddProblemDetails();

            services.AddExceptionHandler<GlobalExceptionHandler>();

            return services;
        }
    }
}

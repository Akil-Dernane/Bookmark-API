using Application.Common.Exceptions;
using Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace API.Common.Exceptions
{
    public sealed class GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger,
        IProblemDetailsService problemDetailsService)
        : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var (statusCode, title) = exception switch
            {
                NotFoundException =>
                    (StatusCodes.Status404NotFound, "Resource not found"),

                ConflictException =>
                    (StatusCodes.Status409Conflict, "Conflict"),

                ValidationException =>
                    (StatusCodes.Status400BadRequest, "Validation failed"),

                DomainException =>
                    (StatusCodes.Status409Conflict, "Conflict"),

                _ =>
                    (StatusCodes.Status500InternalServerError, "Internal server error")
            };

            if (statusCode >= 500)
            {
                logger.LogError(
                    exception,
                    "Unhandled exception occurred. TraceId: {TraceId}",
                    httpContext.TraceIdentifier);
            }
            else
            {
                logger.LogWarning(
                "Request failed with {StatusCode}: {Message}",
                statusCode,
                exception.Message);
            }

            httpContext.Response.StatusCode = statusCode;

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = statusCode >= 500
                    ? "An unexpected error occurred."
                    : exception.Message,
                Instance = httpContext.Request.Path
            };

            problemDetails.Extensions["traceId"] =
                Activity.Current?.Id ?? httpContext.TraceIdentifier;

            return await problemDetailsService.TryWriteAsync(
               new ProblemDetailsContext
               {
                   HttpContext = httpContext,
                   ProblemDetails = problemDetails
               });
        }
    }
}

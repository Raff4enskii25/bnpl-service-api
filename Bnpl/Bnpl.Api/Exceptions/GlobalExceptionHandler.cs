using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Bnpl.Api.Exceptions
{
    public sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly IProblemDetailsService _problemDetailsService;
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(
            IProblemDetailsService problemDetailsService,
            ILogger<GlobalExceptionHandler> logger)
        {
            _problemDetailsService = problemDetailsService;
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
        {
            if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
            {
                _logger.LogInformation("The request {Method} {Path} has been cancelled by client.",
                    httpContext.Request.Method, httpContext.Request.Path);

                httpContext.Response.StatusCode = StatusCodes.Status499ClientClosedRequest;

                return true;
            }

            var statusCode = exception switch
            {
                BadHttpRequestException => StatusCodes.Status400BadRequest,
                ResourceNotFoundException => StatusCodes.Status404NotFound,
                DuplicateNameException => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError
            };

            if (statusCode == StatusCodes.Status500InternalServerError)
            {
                _logger.LogError(exception, "Unhandled exception during request execution {Method} {Path}",
                    httpContext.Request.Method, httpContext.Request.Path);
            }
            else
            {
                _logger.LogWarning("The request {Method} {Path} was rejected with code {StatusCode}",
                    httpContext.Request.Method, httpContext.Request.Path, statusCode);
            }

            httpContext.Response.StatusCode = statusCode;

            string detail;

            if (exception is DuplicateNameException or ResourceNotFoundException)
                detail = exception.Message;
            else if (statusCode == StatusCodes.Status500InternalServerError)
                detail = "Internal server error.";
            else
                detail = "Incorrect request.";

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = "Error processing request.",
                Detail = detail
            };

            return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = problemDetails
            });
        }
    }
}
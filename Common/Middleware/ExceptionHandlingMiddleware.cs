using System.ComponentModel.DataAnnotations;
using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using SchoolManagement.Common.Exceptions;
using SchoolManagement.Common.Responses;

namespace SchoolManagement.Common.Middleware
{
    /// <summary>
    /// Global exception handling middleware that catches all unhandled exceptions 
    /// and returns standardized JSON error responses.
    /// 
    /// This eliminates the need for repetitive try/catch blocks in every controller action.
    /// To use: remove all try/catch blocks from controllers and let exceptions propagate here.
    /// </summary>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (ConflictException ex)
            {
                _logger.LogWarning(ex, "Conflict: {Message}", ex.Message);
                await WriteErrorResponse(context, StatusCodes.Status409Conflict,
                    "Conflict occurred while processing the request.", ex);
            }
            catch (ForbiddenException ex)
            {
                _logger.LogWarning(ex, "Forbidden: {Message}", ex.Message);
                await WriteErrorResponse(context, StatusCodes.Status403Forbidden,
                    "You do not have permission to perform this action.", ex);
            }
            catch (NotFoundException ex)
            {
                _logger.LogWarning(ex, "Not Found: {Message}", ex.Message);
                await WriteErrorResponse(context, StatusCodes.Status404NotFound,
                    "Resource not found.", ex);
            }
            catch (ValidationException ex)
            {
                _logger.LogWarning(ex, "Validation Error: {Message}", ex.Message);
                await WriteErrorResponse(context, StatusCodes.Status400BadRequest,
                    ex.Message, null);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Unauthorized: {Message}", ex.Message);
                await WriteErrorResponse(context, StatusCodes.Status401Unauthorized,
                    "Unauthorized access.", ex);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled Exception: {Message}", ex.Message);
                await WriteErrorResponse(context, StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred.", ex);
            }
        }

        private static async Task WriteErrorResponse(HttpContext context, int statusCode, string message, Exception? ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            var errors = ex != null
                ? new[] { ex.Message, ex.InnerException?.Message }.Where(e => e != null).ToArray()
                : null;

            var response = new ApiErrorResponse(
                statusCode,
                message,
                errors,
                context.TraceIdentifier);

            await context.Response.WriteAsJsonAsync(response);
        }
    }
}


using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MyApp.Application.Common.Models;
using System.Net;

namespace MyApp.API.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger)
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
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Exception occurred while processing {Path}",
                    context.Request.Path);

                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(
            HttpContext context, Exception exception)
        {
            var statusCode = (int)HttpStatusCode.InternalServerError;
            var message = "An unexpected error occurred.";
            List<string>? errors = null;

            var sqlException = GetSqlException(exception);

            if (exception is AppException appException)
            {
                statusCode = appException.StatusCode;
                message = appException.Message;
                errors = appException.Errors;
            }
            else if (sqlException != null)
            {
                (statusCode, message) = GetSqlError(sqlException);
            }
            else if (exception is DbUpdateException)
            {
                statusCode = 500;
                message = "Database operation failed.";
            }

            context.Response.Clear();
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            var response = ApiResponse<object>.Fail(
                statusCode,
                message,
                errors ?? new List<string> { message });

            await context.Response.WriteAsJsonAsync(response);
        }

        private static SqlException? GetSqlException(Exception exception)
        {
            while (exception != null)
            {
                if (exception is SqlException sqlException)
                    return sqlException;

                exception = exception.InnerException!;
            }

            return null;
        }

        private static (int StatusCode, string Message) GetSqlError(
            SqlException exception)
        {
            return exception.Number switch
            {
                2627 or 2601 =>
                    (409, "Duplicate record already exists."),

                547 =>
                    (409, "This record is referenced by another record."),

                515 =>
                    (400, "A required database field is missing."),

                245 =>
                    (400, "Invalid data type conversion."),

                5472 =>
                    (400, "Database constraint validation failed."),

                _ =>
                    (500, "A database error occurred.")
            };
        }
    }
}

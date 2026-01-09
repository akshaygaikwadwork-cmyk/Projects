using Azure;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;

namespace AttendanceWebAPI
{
    internal sealed class GlobalExcepHandle : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var response = new ErrorResponse();
            if (exception is NullReferenceException)
            {
                NullReferenceException nullReferenceException = (NullReferenceException)exception;
                response = new ErrorResponse()
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    ExceptionMessage = "Null exception handling",
                    Title = "No Data Found"
                };
                httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);
                return true;
            }
            else if (exception is DbUpdateException)
            {
                DbUpdateException dbUpdateException = (DbUpdateException)exception;
                if (dbUpdateException.InnerException != null)
                {
                    if (dbUpdateException.InnerException.Message.Contains("Violation of UNIQUE KEY constraint"))
                    {
                        response = new ErrorResponse()
                        {
                            StatusCode = StatusCodes.Status500InternalServerError,
                            ExceptionMessage = dbUpdateException.InnerException.Message,
                            Title = "Unique Key Constraints Error"
                        };
                    }
                    if (dbUpdateException.InnerException.Message.Contains("Violation of PRIMARY KEY constraint"))
                    {
                        response = new ErrorResponse()
                        {
                            StatusCode = StatusCodes.Status500InternalServerError,
                            ExceptionMessage = dbUpdateException.InnerException.Message,
                            Title = "Primary Key Constraints Error"
                        };
                    }
                }
                httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);
                return true;
            }
            else if (exception is not NotImplementedException)
            {
                response = new ErrorResponse()
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    ExceptionMessage = exception.Message,
                    Title = "Something went wrong"
                };
                httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);
                return true;
            }
            return false;
        }
    }
}

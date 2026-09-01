using Microsoft.AspNetCore.Mvc;
using Project.Exceptions;

namespace Project.MiddleWare
{
    public class GlobalExceptionHandling
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionHandling> _logger;

        public GlobalExceptionHandling(RequestDelegate next, ILogger<GlobalExceptionHandling> logger)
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
                _logger.LogError(ex, "Unhandled exception occurred");

                var (status, title) = ex switch
                {
                    MovieNotFoundException => (StatusCodes.Status404NotFound, "Movie Not Found"),
                    AuditoriumNotFoundException => (StatusCodes.Status404NotFound, "Auditorium Not Found"),
                    ShowTimeNotFoundException => (StatusCodes.Status404NotFound, "Show Time Not Found"),
                    CustomerNotFoundException => (StatusCodes.Status404NotFound, "Customer Not Found"),
                    BookingNotFoundException => (StatusCodes.Status404NotFound, "Booking Not Found"),
                    MovieAlreadyExistsException => (StatusCodes.Status409Conflict, "Movie Already Exists"),
                    MovieHasActiveShowTimesException => (StatusCodes.Status409Conflict, "Movie Has Active Show Times"),
                    AuditoriumHasActiveShowTimesException => (StatusCodes.Status409Conflict, "Auditorium Has Active Show Times"),
                    InvalidBookingExceptioncs => (StatusCodes.Status400BadRequest, "Invalid Booking"),
                    _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred")
                };

                await WriteProblemDetails(context, status, title, ex.Message);
            }
        }

        private static async Task WriteProblemDetails(HttpContext ctx, int status, string title, string detail)
        {
            ctx.Response.StatusCode = status;
            ctx.Response.ContentType = "application/problem+json";

            var problem = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = detail,
                Type = $"https://httpstatuses.com/{status}",
                Instance = ctx.Request.Path
            };

            await ctx.Response.WriteAsJsonAsync(problem);
        }
    }
}
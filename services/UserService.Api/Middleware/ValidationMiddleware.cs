using System.Net;
using FluentValidation;
namespace UserService.Api.Middleware
{
    public class ValidationMiddleware
    {
        private readonly RequestDelegate _next;
        public ValidationMiddleware(RequestDelegate next)
        {
                _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try {
                // Example validation: Check for a custom header
                await _next(context);
            }
            catch (Exception ex)
            {
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                context.Response.ContentType = "application/json";

                var result = ex.Message;

                await context.Response.WriteAsJsonAsync(new { errors = result });
            }
            // Call the next middleware in the pipeline
            
        }
    }
}

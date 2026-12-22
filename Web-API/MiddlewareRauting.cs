using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace Web_API
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class MiddlewareRauting
    {
        private readonly RequestDelegate _next;

        public MiddlewareRauting(RequestDelegate next)
        {
            _next = next;
        }

        public Task Invoke(HttpContext httpContext, IRatingService ratingService)
        {
            Rating rating = new Rating();
            rating.Host = httpContext.Request.Host.ToString();
            rating.Method = httpContext.Request.Method;
            rating.Path = httpContext.Request.Path;
            rating.Referer = httpContext.Request.Headers.Referer;
            rating.UserAgent = httpContext.Request.Headers.UserAgent;
            rating.RecordDate = DateTime.Now;
            int rowAffected = ratingService.AddRating(rating);
            if (rowAffected < 1)
                throw (new Exception("Didn't add Rating"));
            return _next(httpContext);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class MiddlewareRautingExtensions
    {
        public static IApplicationBuilder UseMiddlewareRauting(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<MiddlewareRauting>();
        }
    }
}

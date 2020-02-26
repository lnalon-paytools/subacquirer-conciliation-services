using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Broadcaster.Middleware
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class OriginMiddleware
    {
        private readonly RequestDelegate _next;

        public OriginMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public Task Invoke(HttpContext httpContext)
        {
            var rc = new RouteContext(httpContext);
            var values = rc.RouteData.Values;


            var key =  httpContext.GetRouteValue("keyOrigin");

            return _next(httpContext);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class OriginMiddlewareExtensions
    {
        public static IApplicationBuilder UseOriginMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<OriginMiddleware>();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Broadcaster.Filter
{
    public class OriginFilter : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var param = context.RouteData.Values["keyOrigin"];
            var headerMode = context.HttpContext.Request.Headers["mode"];



            await next();
        }
    }
}

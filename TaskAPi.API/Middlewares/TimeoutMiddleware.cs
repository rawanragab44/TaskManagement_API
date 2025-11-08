using TaskAPI.Application.Responses;

namespace TaskAPi.API.Middlewares
{
    public class TimeoutMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly TimeSpan _timeout;
        public TimeoutMiddleware(RequestDelegate next, TimeSpan? timeout = null)
        {
            _next = next;
            _timeout = timeout ?? TimeSpan.FromSeconds(30); // to be ignored after 30 sec
        }
        public async Task InvokeAsync(HttpContext context)
        {
            using var cts = new CancellationTokenSource(_timeout);
            var originalToken = context.RequestAborted;

            try
            {
                using var linked = CancellationTokenSource.CreateLinkedTokenSource(cts.Token, originalToken);
                context.RequestAborted = linked.Token;

                var task = _next(context);
                var completed = await Task.WhenAny(task, Task.Delay(Timeout.Infinite, linked.Token));
                if (completed != task)
                {
                    if (!context.Response.HasStarted)
                    {
                        context.Response.Clear();
                        context.Response.StatusCode = (int)Error_Codes.TimeOut;
                        context.Response.ContentType = "application/json; charset=utf-8";
                        await context.Response.WriteAsJsonAsync(new
                        {
                            success = false,
                            code = (int)TaskAPI.Application.Responses.Error_Codes.ServerError,
                            message = "Request timed out."
                        });
                    }
                    return;
                }


                await task;
            }
            finally
            {
                
            }
        }
    }

    public static class TimeoutMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestTimeout(this IApplicationBuilder app, TimeSpan? timeout = null)
            => app.UseMiddleware<TimeoutMiddleware>(timeout);
    }
}


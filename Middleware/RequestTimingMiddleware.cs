using System.Diagnostics;

namespace Assignment21.Middleware
{
    public class RequestTimingMiddleware
    {
        private readonly RequestDelegate _next;
        public RequestTimingMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopWatch = Stopwatch.StartNew();
            Console.WriteLine("Started!");
            await _next.Invoke(context);
            stopWatch.Stop();
            Console.WriteLine($"Time = {stopWatch.ElapsedMilliseconds} ms");
        }
    }
}

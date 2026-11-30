using System.Diagnostics;

namespace CostCalculator.Api.Middlewares
{
    public class RequestsTimerMiddleware
    {
        private readonly ILogger<RequestsTimerMiddleware> _logger;
        private readonly RequestDelegate _next;
        public RequestsTimerMiddleware(ILogger<RequestsTimerMiddleware> logger, RequestDelegate next)
        {
            _logger = logger;
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Stopwatch sw = Stopwatch.StartNew();
            try
            {
                await _next(context);
            }
            finally
            {
                sw.Stop();
                _logger.LogInformation("Request {Request} {Path} took {ElapsedTime}ms.", context.Request.Method, context.Request.Path, sw.ElapsedMilliseconds);
            }

        }
    }
}

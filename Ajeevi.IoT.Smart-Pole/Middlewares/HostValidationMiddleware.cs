namespace Ajeevi.IoT.Smart_Pole.Middlewares
{
    public class HostValidationMiddleware
    {
        private readonly RequestDelegate _next;

        // Allowed domains
        private readonly List<string> _allowedHosts = new List<string>
        {
            "localhost",
            "vmdweb.puducherrysmartcity.in",
            "vmdapi.puducherrysmartcity.in",
            "10.100.7.73"
        };

        public HostValidationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            var host = context.Request.Host.Host;

            if (!_allowedHosts.Contains(host))
            {
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("Invalid Host Header");
                return;
            }

            await _next(context);
        }
    }
}
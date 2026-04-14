namespace Ajeevi.IoT.Smart_Pole.Middlewares
{
    public class SecurityHeadersMiddleware
    {
        private readonly RequestDelegate _next;

        public SecurityHeadersMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            context.Response.OnStarting(() =>
            {
                // 🔐 Prevent XSS
                context.Response.Headers["X-XSS-Protection"] = "1; mode=block";

                // 🔐 Prevent clickjacking
                context.Response.Headers["X-Frame-Options"] = "DENY";

                // 🔐 Prevent MIME sniffing
                context.Response.Headers["X-Content-Type-Options"] = "nosniff";

                // 🔐 Strict Transport Security
                context.Response.Headers["Strict-Transport-Security"] = "max-age=31536000; includeSubDomains";

                // 🔐 Content Security Policy
                context.Response.Headers["Content-Security-Policy"] =
                    "default-src 'self'; img-src 'self' data:; script-src 'self'; style-src 'self';";

                // 🔐 Referrer Policy
                context.Response.Headers["Referrer-Policy"] = "no-referrer";

                // 🔐 Permissions Policy
                context.Response.Headers["Permissions-Policy"] = "geolocation=(), microphone=()";

                return Task.CompletedTask;
            });

            await _next(context);
        }
    }
}
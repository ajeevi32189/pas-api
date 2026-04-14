namespace Ajeevi.IoT.Smart_Pole.Middlewares
{
    public class HideServerInfoMiddleware
    {
        private readonly RequestDelegate _next;

        public HideServerInfoMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            context.Response.OnStarting(() =>
            {
                // ❌ Remove server headers
                context.Response.Headers.Remove("Server");
                context.Response.Headers.Remove("X-Powered-By");
                context.Response.Headers.Remove("X-AspNet-Version");
                context.Response.Headers.Remove("X-AspNetMvc-Version");

                return Task.CompletedTask;
            });

            await _next(context);
        }
    }
}
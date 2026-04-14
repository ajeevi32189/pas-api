using Ajeevi.IoT.Smart_Pole.Services;

namespace Ajeevi.IoT.Smart_Pole.Middlewares
{
    public class TokenBlacklistMiddleware
    {
        private readonly RequestDelegate _next;

        public TokenBlacklistMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, TokenService tokenService)
        {
            var authHeader = context.Request.Headers["Authorization"].ToString();

            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
            {
                var token = authHeader.Replace("Bearer ", "");

                var isRevoked = await tokenService.IsTokenRevoked(token);

                if (isRevoked)
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Token is revoked");
                    return;
                }
            }

            await _next(context);
        }
    }
}
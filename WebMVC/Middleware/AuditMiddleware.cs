namespace WebMVC.Middleware
{
    public class AuditMiddleware
    {
        private readonly RequestDelegate _next;

        public AuditMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            context.Items["AuditUserId"] =
                context.User?.FindFirst("UserId")?.Value;

            context.Items["AuditUsername"] =
                context.User?.Identity?.Name;

            context.Items["AuditIp"] =
                context.Connection.RemoteIpAddress?.ToString();

            context.Items["AuditAgent"] =
                context.Request.Headers["User-Agent"].ToString();

            await _next(context);
        }
    }
}

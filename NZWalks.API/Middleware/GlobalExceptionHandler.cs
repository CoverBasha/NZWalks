using System.Net;
using System.Threading.Tasks;

namespace NZWalks.API.Middleware
{
    public class GlobalExceptionHandler
    {
        private readonly ILogger logger;
        private readonly RequestDelegate next;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, RequestDelegate next)
        {
            this.logger = logger;
            this.next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch(Exception ex)
            {
                var errorId = Guid.NewGuid();
                logger.LogError(ex, $"{errorId} : {ex.Message}");
        
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";
        
                await context.Response.WriteAsJsonAsync(new { Id = errorId, Message = ex.Message });
            }
        }
    }
}

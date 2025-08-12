namespace tranProject.API.Middleware
{
    public class rateLimmetMiddleware(RequestDelegate next)
    {
        public DateTime lastTime = DateTime.Now;
        public async Task InvokeAsync(HttpContext context)
        {
    
            if ((DateTime.Now - lastTime).TotalSeconds < 2)
            {
                context.Response.StatusCode = 429; // Too Many Requests
                await context.Response.WriteAsync("Rate limit exceeded. Please try again later.");
                
                return;
            }
            await next(context); 
            lastTime = DateTime.Now;
        }
    }
}

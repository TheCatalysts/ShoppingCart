namespace ShoppingCart.Middleware
{
    public static class MiddlewareExtensions
    {
        public static WebApplication UseGlobalExceptionHandler(this WebApplication app)
        {
            app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
            return app;
        }
    }
}

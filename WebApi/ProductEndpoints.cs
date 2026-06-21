namespace WebApi
{
    public static class ProductEndpoints
    {
        public static IResult GetProduct()
        
        {
            return Results.Ok("Success");
        }
        public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/product", GetProduct);
            return app;
        }
    }
}

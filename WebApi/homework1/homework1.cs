namespace WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();

            app.MapGet("/", () => "Welcome to MyHomeWeb!");

            app.MapGet("/hello/{name}", (string name) =>
            {
                return $"Hello, {name}!";
            });

            app.MapGet("/api/status", () =>
            {
                return new
                {
                    message = "MyHomeWeb is running",
                    time = DateTime.Now
                };
            });

            app.Run();
        }
    }
}
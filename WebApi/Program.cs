//using Microsoft.AspNetCore.Mvc;
//namespace WebApi
//{
//    public class Product
//    {
//        private static int nextId = 1;
//        public int Id { get; set; }
//        public string Title { get; set; } = string.Empty;
//        public int Price { get; set; }
//        public int Count { get; set; }
//        public int Discount { get; set; }
//        public bool IsActive { get; set; }

//        public Product()
//        {
//            Id = nextId++;
//        }
//    }
//    public class Program
//    {
//        public static void Main(string[] args)
//        {
//            var builder = WebApplication.CreateBuilder(args);
//            var app = builder.Build();
//            List<Product> products = new();
//            app.MapGet("/", () => "Main Page!");
//            app.MapGet("/product", () =>
//            {
//                List<Product> activeProducts = new();
//                foreach (var item in products)
//                {
//                    if (item.IsActive)
//                    {
//                        activeProducts.Add(item);
//                    }
//                }
//                return activeProducts;
//            });
//            app.MapGet("/product/{id}", (int id) =>
//            {
//                foreach (var item in products)
//                {
//                    if (item.Id == id)
//                    {
//                        return Results.Ok(item);
//                    }
//                }
//                return Results.StatusCode(404);
//            });
//            app.MapPost("/product", (Product product) =>
//            {
//                foreach (var item in products)
//                {
//                    if (item.Title == product.Title)
//                    {
//                        return Results.StatusCode(400);
//                    }
//                }
//                products.Add(product);

//                return Results.Ok(product);
//            });
//            app.MapDelete("/product/{id}", (int id) =>
//            {
//                for (int i = 0; i < products.Count; i++)
//                {
//                    if (products[i].Id == id)
//                    {
//                        Product product = products[i];
//                        products.RemoveAt(i);
//                        return Results.Ok(product);
//                    }
//                }
//                return Results.StatusCode(404);
//            });

//            app.MapPut("/product/{id}", (int id, Product newProduct) =>
//            {
//                foreach (var item in products)
//                {
//                    if (item.Id == id)
//                    {
//                        item.Title = newProduct.Title;
//                        item.Price = newProduct.Price;
//                        item.Count = newProduct.Count;
//                        item.Discount = newProduct.Discount;
//                        item.IsActive = newProduct.IsActive;

//                        return Results.Ok(item);
//                    }
//                }

//                return Results.StatusCode(404);
//            });

//            app.Run();
//        }
//    }
//}











//using Microsoft.AspNetCore.Mvc;
//using Microsoft.OpenApi;

//namespace WebApi
//{
//    public class Product
//    {
//        public string Title { get; set; } = String.Empty;
//        public int Price { get; set; } = 0;
//    }
//    public class Program
//    {
//        public static void Main(string[] args)
//        {
//            var builder = WebApplication.CreateBuilder(args);
//            builder.Services.AddEndpointsApiExplorer();
//            builder.Services.AddSwaggerGen(c =>
//            {
//                c.SwaggerDoc("v1", new OpenApiInfo
//                {
//                    Title = "MyFirstWebServer",
//                    Version = "v1"
//                });
//            });
//            var app = builder.Build();
//            if (app.Environment.IsDevelopment())
//            {
//                app.UseSwagger();
//                app.UseSwaggerUI(c =>
//                {
//                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "MyFirstWebServer v1");
//                });
//            }
//            app.MapProductEndpoints();
//            /*
//             *route - Путь.
//             *Endpoint - Конечная точка.
//             */
//            app.MapGet("/", () => "Main Page!");
//            app.MapGet("/product", ([FromQuery] string? q) =>
//            {
//                app.Logger.LogInformation("Test Log Information");
//                app.Logger.LogError("My Error Log");
//                return new Product() { Title = q, Price = 20 };
//            });
//            app.MapGet("/product/{title}/{id}", (string title, int id) =>
//            {
//                return $"Product. Title: {title} Id: {id} Page!";
//            });

//            app.MapPost("/product", ([FromBody] Product product) =>
//            {
//                return Results.Created("product/5", product);
//            });


//            app.Run();
//        }
//    }
//}

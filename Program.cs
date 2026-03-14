var builder = WebApplication.CreateBuilder(args);

// Dodaj CORS konfiguraciju
builder.Services.AddCors();

var app = builder.Build();

app.UseCors(policy => policy
    .AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader());

// Minimal API endpoint sa JSON strukturom
app.MapGet("/api/productlist", () =>
{
    return new[]
    {
        new {
            Id = 1,
            Name = "Laptop",
            Price = 1200.50,
            Stock = 25,
            Category = new { Id = 101, Name = "Elektronika" }
        },
        new {
            Id = 2,
            Name = "Slušalice",
            Price = 50.00,
            Stock = 100,
            Category = new { Id = 102, Name = "Dodaci" }
        }
    };
});

app.Run();


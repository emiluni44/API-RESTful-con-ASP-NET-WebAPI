using Microsoft.EntityFrameworkCore;
using MiApi.Models;

var builder = WebApplication.CreateBuilder(args);

// DB en memoria
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseInMemoryDatabase("TareasDb"));

// JSON config (camelCase + evitar ciclos)
builder.Services.AddControllers()
    .AddJsonOptions(opt =>
    {
        opt.JsonSerializerOptions.PropertyNamingPolicy = null;
        opt.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Middleware de errores global
app.UseExceptionHandler(appError =>
{
    appError.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsync(
            "{\"error\":\"Error interno del servidor\"}");
    });
});

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Mi API v1");
    c.RoutePrefix = ""; // Swagger en /
});

app.UseStaticFiles();
app.MapControllers();

app.Run();
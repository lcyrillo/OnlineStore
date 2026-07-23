using OnlineStore.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using OnlineStore.Application.Interfaces;
using OnlineStore.Infrastructure.Repositories;
using OnlineStore.Application.Services;
using OnlineStore.Domain.Entities;

var builder = WebApplication.CreateBuilder(args);

// Subsitua a linha do UseInMemoryDatabase por esta:
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Host=db;Database=OnlineStoreDb;Username=postgres;Password=postgres";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));
    
// 1. Dependency Injection Setup
// Add services to the container.
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ISaleService, SaleService>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseDefaultFiles(); // Serves index.html automatically
app.UseStaticFiles();  // Serves files from wwwroot/

// 2. Product Endpoints
app.MapGet("/api/products", async (IProductRepository repo) => 
    Results.Ok(await repo.GetAllAsync()));

app.MapPost("/api/products", async (Product product, IProductRepository repo) =>
{
    await repo.AddAsync(product);
    return Results.Created($"/api/products/{product.Id}", product);
});

// 3. Sales & Inventory Endpoint
app.MapPost("/api/sales", async (Guid productId, int quantity, ISaleService saleService) =>
{
    var (success, message) = await saleService.ProcessSaleAsync(productId, quantity);
    return success ? Results.Ok(new { Message = message }) : Results.BadRequest(new { Error = message });
});

// Garante que o banco e as tabelas sejam criados automaticamente ao subir
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.Run();

using InventoryHub.Application.Abstractions;
using InventoryHub.Application.Products;
using InventoryHub.Application.Services;
using InventoryHub.Application.Orders;
using InventoryHub.Api.Exceptions;
using InventoryHub.Infrastructure.Persistence;
using InventoryHub.Infrastructure.Messaging;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Check Kafka configuration
var kafkaServers = builder.Configuration["Kafka:BootstrapServers"];

Console.WriteLine(
    $"Kafka BootstrapServers: {kafkaServers ?? "NOT FOUND"}");

// Controllers
builder.Services.AddControllers();

// Global exception handling
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Database abstraction
builder.Services.AddScoped<IInventoryHubDbContext>(sp =>
    sp.GetRequiredService<ApplicationDbContext>());

// Event publisher - Kafka
builder.Services.AddSingleton<IEventPublisher, KafkaEventPublisher>();

// Low-stock notifier - RabbitMQ
builder.Services.AddSingleton<ILowStockNotifier, RabbitMqLowStockNotifier>();

// Order event publisher - RabbitMQ
builder.Services.AddSingleton<IOrderEventPublisher, RabbitMqOrderPublisher>();

// Application services
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

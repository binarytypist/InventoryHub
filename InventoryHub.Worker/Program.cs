using InventoryHub.Worker.Consumers;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHostedService<StockEventConsumer>();
builder.Services.AddHostedService<LowStockConsumer>();

var host = builder.Build();

host.Run();

using InventoryHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace InventoryHub.Application.Abstractions;

public interface IInventoryHubDbContext
{
    DbSet<Product> Products { get; }

    DbSet<InventoryItem> InventoryItems { get; }

    DbSet<StockMovement> StockMovements { get; }

    DbSet<Order> Orders { get; }

    DbSet<OrderItem> OrderItems { get; }

   // DatabaseFacade is an EF Core class exposed by DbContext.Database.
    DatabaseFacade Database { get; }

   DbSet<OutboxMessage> OutboxMessages { get; }

    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

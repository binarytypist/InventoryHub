
using InventoryHub.Application.Abstractions;
using InventoryHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryHub.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IInventoryHubDbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();

    public DbSet<StockMovement> StockMovements => Set<StockMovement>();

    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    
    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.SKU)
                .HasMaxLength(50)
                .IsRequired();

            entity.HasIndex(p => p.SKU)
                .IsUnique();

            entity.Property(p => p.Name)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(p => p.PurchasePrice)
                .HasPrecision(18, 2);

            entity.Property(p => p.SellingPrice)
                .HasPrecision(18, 2);

            entity.HasOne(p => p.Inventory)
                .WithOne(i => i.Product)
                .HasForeignKey<InventoryItem>(i => i.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<InventoryItem>(entity =>
        {
            entity.HasKey(i => i.Id);

            entity.HasIndex(i => i.ProductId)
                .IsUnique();
        });

        modelBuilder.Entity<StockMovement>(entity =>
        {
            entity.HasKey(m => m.Id);

            entity.HasIndex(m => new
            {
                m.ProductId,
                m.CreatedAt
            });
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);

            entity.Property(o => o.Status)
                .IsRequired();

            entity.Ignore(o => o.TotalAmount);

            entity.HasMany(o => o.Items)
                .WithOne()
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Navigation(o => o.Items)
                .UsePropertyAccessMode(PropertyAccessMode.Field);

            entity.HasIndex(o => o.CreatedAt);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(i => i.Id);

            entity.Property(i => i.SKU)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(i => i.ProductName)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(i => i.UnitPrice)
                .HasPrecision(18, 2);

            entity.Ignore(i => i.LineTotal);

            entity.HasOne<Product>()
                .WithMany()
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(i => i.OrderId);

            entity.HasIndex(i => i.ProductId);
        });

        modelBuilder.Entity<OutboxMessage>(entity =>
{
    entity.HasKey(x => x.Id);

    entity.Property(x => x.Type)
        .HasMaxLength(500)
        .IsRequired();

    entity.Property(x => x.Payload)
        .IsRequired();

    entity.Property(x => x.Error);

    entity.HasIndex(x => x.OccurredAt);

    entity.HasIndex(x => x.ProcessedAt);
});
    }
}

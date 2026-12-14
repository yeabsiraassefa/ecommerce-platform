using ECommerce.Orders.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Orders.Data;

public class OrderDbContext : DbContext
{
    // Receive database settings from Program.cs.
    public OrderDbContext(DbContextOptions<OrderDbContext> options)
        : base(options)
    {
    }

    // Access points for querying and saving these entities.
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    // Describe how our entities map to database tables.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Group this context's tables under the "orders" schema.
        modelBuilder.HasDefaultSchema("orders");

        // One order has many items.
        // OrderItem.OrderId points to the order it belongs to.
        modelBuilder.Entity<Order>()
            .HasMany(order => order.Items)
            .WithOne()
            .HasForeignKey(item => item.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        // The shipping address belongs to its order.
        // Store its properties as columns in the Orders table.
        modelBuilder.Entity<Order>()
            .OwnsOne(order => order.ShippingAddress);
    }
}
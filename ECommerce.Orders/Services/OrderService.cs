using ECommerce.Orders.Data;
using ECommerce.Orders.Entities;
using ECommerce.Orders.Models;
using System.Security.Claims;

namespace ECommerce.Orders.Services;

public class OrderService {
    private readonly OrderDbContext _context;
    private readonly ProductCatalogClient _products;

    // ASP.NET Core supplies both dependencies.
    public OrderService(
        OrderDbContext context,
        ProductCatalogClient products)
    {
        _context = context;
        _products = products;
    }

    // Return the saved order, or null if a requested product is missing.
    public async Task<Order?> CreateOrderAsync(OrderInputModel input, ClaimsPrincipal user, CancellationToken cancellationToken)
    {
        // The controller will validate the input before calling us.
        // This also guards against calling the service without an address.
        var address = input.ShippingAddress
            ?? throw new ArgumentException("Shipping address is required.");

        var now = DateTime.UtcNow;

        // Create the order object in memory.
        var order = new Order
        {
            EmailAddress = input.EmailAddress,
            Status = "Pending",
            CreatedAt = now,
            UpdatedAt = now,

            // Copy the input address into our entity.
            ShippingAddress = new ShippingAddress
            {
                Street = address.Street,
                City = address.City,
                State = address.State,
                ZipCode = address.ZipCode,
                Country = address.Country
            }
        };

        // Process each product line the client requested.
        foreach (var requestedItem in input.Items)
        {
            // Ask the Products API for the product's current details.
            var product = await _products.GetProductAsync(
                requestedItem.ProductId, user, cancellationToken);

            if (product == null)
            {
                // Nothing has been saved yet, so no partial order remains.
                return null;
            }

            // Preserve the product's name and price for this order.
            var item = new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Quantity = requestedItem.Quantity,
                UnitPrice = product.Price
            };

            // Add the line to the order's in-memory list.
            order.Items.Add(item);

            // Add this line's cost to the running total.
            order.TotalAmount += item.Quantity * item.UnitPrice;
        }

        // Track the order AND its related items for insertion.
        _context.Orders.Add(order);

        // Save them together. EF Core sets the generated IDs
        // and links each item's OrderId to the new order.
        await _context.SaveChangesAsync(cancellationToken);

        return order;
    }
}
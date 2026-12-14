namespace ECommerce.Orders.Entities;

// Represents one complete customer order.
public class Order
{
    public int Id { get; set; }

    // The customer's email address.
    public string EmailAddress { get; set; } = string.Empty;

    // All product lines belonging to this order.
    // new() creates an empty list of OrderItem objects.
    public List<OrderItem> Items { get; set; } = new();

    // Sum of Quantity * UnitPrice for every item.
    // Our service will calculate this; the client won't choose it.
    public decimal TotalAmount { get; set; }

    // New orders start with the status "Pending".
    public string Status { get; set; } = "Pending";

    // The address where this order should be delivered.
    // new() creates an empty ShippingAddress object.
    public ShippingAddress ShippingAddress { get; set; } = new();

    // When the order was created and last updated.
    // UTC gives us a consistent time reference.
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
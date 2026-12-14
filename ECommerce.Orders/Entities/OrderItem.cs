namespace ECommerce.Orders.Entities;

// One line in an order, such as "2 footballs at 4990 eahc":
public class OrderItem
{
    public int Id { get; set; }

    // Identifies the order this item belongs to.
    public int OrderId { get; set; }

    // Identifies the product from the Products API.
    public int ProductId { get; set; }

    // Store the name and price at the time of purchase.
    // Later product changes should not change an existing order.
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }

    // How many units of this product were ordered.
    public int Quantity { get; set; }
}
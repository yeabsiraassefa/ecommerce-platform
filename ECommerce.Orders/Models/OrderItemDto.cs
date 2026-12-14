namespace ECommerce.Orders.Models;

// One line in the order response.
public class OrderItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }

    // The price per unit when the order was placed.
    public decimal UnitPrice { get; set; }
}
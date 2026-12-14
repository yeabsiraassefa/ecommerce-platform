namespace ECommerce.Orders.Models;

// Full details returned when requesting one specific order.
public class OrderDto
{
    public int Id { get; set; }
    public string EmailAddress { get; set; } = string.Empty;

    // Include every order line in the response.
    public List<OrderItemDto> Items { get; set; } = new();

    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;

    public ShippingAddressDto ShippingAddress { get; set; } = new();

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
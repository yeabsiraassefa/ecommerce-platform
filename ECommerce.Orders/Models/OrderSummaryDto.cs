namespace ECommerce.Orders.Models;

// Shorter response for GET /api/orders.
// The assignment's list response omits items and shipping details.
public class OrderSummaryDto
{
    public int Id { get; set; }
    public string EmailAddress { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
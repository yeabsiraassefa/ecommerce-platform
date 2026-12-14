namespace ECommerce.Orders.Models;

// Response for GET /api/orders/users/{username}.
// The assignment omits the email field from this response.
public class UserOrderSummaryDto
{
    public int Id { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
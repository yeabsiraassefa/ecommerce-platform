using System.ComponentModel.DataAnnotations;

namespace ECommerce.Orders.Models;

// The complete request body for creating an order.
public class OrderInputModel
{
    // Require a value and check its email format.
    [Required]
    [EmailAddress]
    public string EmailAddress { get; set; } = string.Empty;

    // Reject null and require at least one order item.
    [Required]
    [MinLength(1)]
    public List<OrderItemInputModel> Items { get; set; } = new();

    // The ? allows null, representing an omitted address.
    // [Required] then rejects that missing address during validation.
    [Required]
    public ShippingAddressInputModel? ShippingAddress { get; set; }
}
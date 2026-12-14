using System.ComponentModel.DataAnnotations;

namespace ECommerce.Orders.Models;

// One product and the quantity the customer wants.
public class OrderItemInputModel
{
    // The product ID must be positive.
    // We'll separately check that the product exists.
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    // Require at least one unit.
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}
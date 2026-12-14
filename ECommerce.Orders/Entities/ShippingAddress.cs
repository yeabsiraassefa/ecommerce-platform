namespace ECommerce.Orders.Entities;

// The delivery address assoicated with an order.
// We'll configure hwo EF core stores this inside the order.
public class ShippingAddress {
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
}
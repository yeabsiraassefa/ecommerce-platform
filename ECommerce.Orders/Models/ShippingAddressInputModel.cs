using System.ComponentModel.DataAnnotations;

namespace ECommerce.Orders.Models;

// Delivery address received from the client.
public class ShippingAddressInputModel
{
    [Required]
    public string Street { get; set; } = string.Empty;

    [Required]
    public string City { get; set; } = string.Empty;

    // Optional because not every address has a state.
    public string State { get; set; } = string.Empty;

    [Required]
    public string ZipCode { get; set; } = string.Empty;

    [Required]
    public string Country { get; set; } = string.Empty;
}
namespace ECommerce.Orders.Models;

// Describes the JSON received from the Products API.
// This is not an entity stored by the Orders database.
public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int CategoryId { get; set; }
}
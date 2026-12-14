namespace ECommerce.Products.Models;

// Data our API sends back when returning a product.
public class ProductDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    // Return the category's ID, as required by the assignment.
    // We don't include the entire Category object.
    public int CategoryId { get; set; }
}
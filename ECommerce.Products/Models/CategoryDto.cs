namespace ECommerce.Products.Models;

// Data our API sends back to the client.
public class CategoryDto {
    // Include the ID so the client can identify this category.
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
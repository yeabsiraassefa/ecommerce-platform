namespace ECommerce.Products.Entities;

// An entity represents data we will store in the database.
public class Category {
    public int Id { get; set; }
    // string.Empty means "" — start with an empty string instead of null.
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    // List<Product> means a list containing Product entity objects.
    // new() creates an empty list we can add products to.
    public List<Product> Products { get; set; } = new();
}
namespace ECommerce.Products.Entities;

public class Product {
    public int Id{ get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description {get; set; } = string.Empty;
    public decimal Price { get; set; }

    public int CategoryId { get; set; }

    // The related Category object, so we can access things like Category.Name.
    // null! suppresses the compiler's null warning.
    public Category Category { get; set; }= null!; 
} 
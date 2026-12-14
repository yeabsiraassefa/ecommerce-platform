using System.ComponentModel.DataAnnotations;

namespace ECommerce.Products.Models;

// Data the client sends when creating or updating a product.
public class ProductInputModel {
    // The product must have a non-empty name.
    [Required]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    // Price must be a decimal number between 0 and the maximum decimal value, including both limits
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal Price { get; set; }

    // The client sends the ID of an existing category.
    // CategoryId must be a whole number between 1 and the maximum int value, including both limits
    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
}
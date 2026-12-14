// input models describes the data the client send us
// Provides validartion attributes such as [Required].
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Products.Models;

// Data the client sends when creating or updating a category.
public class CategoryInputModel {
    // Reject a missing, empty or white space only name.
    [Required]
    public string Name { get; set; } = string.Empty;

    // Start witj empty text if no description is provided.
    public string Description { get; set; } = string.Empty;

}


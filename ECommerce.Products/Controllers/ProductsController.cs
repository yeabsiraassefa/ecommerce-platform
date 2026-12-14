using ECommerce.Products.Data;
using ECommerce.Products.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ECommerce.Products.Entities;
using Microsoft.AspNetCore.Authorization;

namespace ECommerce.Products.Controllers;

[Authorize]
[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase {
    // Store the context so our methods can access the database.
    private readonly ProductDbContext _context;

    // ASP.NET Core supplies our configured database context.
    public ProductsController(ProductDbContext context)
    {
        _context = context;
    }

    // GET /api/products: return all products.
    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetProducts()
    {   
    
        // Select the fields needed for each product's response.
        // ToListAsync executes the query and returns a list.
        var products = await _context.Products
            .Select(product => new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CategoryId = product.CategoryId
            })
            .ToListAsync();

        // HTTP 200 with the list, or [] if there are no products.
        return Ok(products);
    }

    // GET /api/products/10: return the product with ID 10.
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        
        // Find one product by its primary key.
        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            // HTTP 404 if that product does not exist.
            return NotFound();
        }

        // Copy the entity's values into our response DTO.
        var dto = new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            CategoryId = product.CategoryId
        };

        // HTTP 200 with one product.
        return Ok(dto);
    }

    // POST /api/products: create a new product.
    [HttpPost]
    public async Task<ActionResult<ProductDto>> CreateProduct (ProductInputModel input) {
        // Check that the category supplied by the client exists,
        var categoryExists = await _context.Categories.AnyAsync(categoryExists => categoryExists.Id == input.CategoryId);

        if(!categoryExists) {
            // HTTP 400: the input refrences a nonexistent category.
            return BadRequest("The specified category does not exist");
        }
        // Convert the client's input into a database entity.
        var product = new Product
        {
            Name = input.Name,
            Description = input.Description,
            Price = input.Price,
            CategoryId = input.CategoryId
        };

        // Mark the product for insertion, then save it.
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        // Build the response, including the database-generated ID.
        var dto = new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            CategoryId = product.CategoryId
        };

        // Return HTTP 201 Created with the DTO.
        // Also include a Location header pointing to GET for this product.
        return CreatedAtAction(
            nameof(GetProduct),
            new { id = product.Id },
            dto);
        }

    // PUT /api/products/10: update the product with ID 10.
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateProduct(
        int id,
        ProductInputModel input)
    {
        // Find the product we want to update.
        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            // HTTP 404: there is no product with this ID.
            return NotFound();
        }

        // Check that the requested category exists.
        // This also allows moving a product to another category.
        var categoryExists = await _context.Categories
            .AnyAsync(category => category.Id == input.CategoryId);

        if (!categoryExists)
        {
            return BadRequest("The specified category does not exist.");
        }

        // Replace the editable values with the client's input.
        // EF Core tracks changes to this entity automatically.
        product.Name = input.Name;
        product.Description = input.Description;
        product.Price = input.Price;
        product.CategoryId = input.CategoryId;

        // Save the changes to PostgreSQL.
        await _context.SaveChangesAsync();

        // HTTP 204: update succeeded, with no response body.
        return NoContent();
    }

    // DELETE /api/products/10: delete the product with ID 10.
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        // Find the product by its primary key.
        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            return NotFound();
        }

        // Mark the product for deletion.
        _context.Products.Remove(product);

        // Execute the deletion in PostgreSQL.
        await _context.SaveChangesAsync();

        return NoContent();
    }

}
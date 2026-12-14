using ECommerce.Products.Data;
using ECommerce.Products.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ECommerce.Products.Entities;
using Microsoft.AspNetCore.Authorization;

namespace ECommerce.Products.Controllers;

[Authorize]
// Enables API behaviour, including automatic input validation.
[ApiController]
// Requests to /api/categories are handled by this controller.
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    // Keep the database context so our endpoint methods can use it.
    private readonly ProductDbContext _context;

    // ASP.NET Core supplies the context we registered in Program.cs.
    public CategoriesController(ProductDbContext context)
    {
        _context = context;
    }

    // Handle GET /api/categories.
    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetCategories()
    {
        // Select the fields we want to return as CategoryDto objects.
        // ToListAsync executes the database query and builds the list.
        // await waits for the result without blocking the thread.
        var categories = await _context.Categories
            .Select(category => new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description
            })
            .ToListAsync();

        // Return HTTP 200 OK with the list as JSON.
        return Ok(categories);
    }

    // Handle Post /api/categories.
    [HttpPost]
    public async Task<ActionResult<CategoryDto>> CreateCategory(CategoryInputModel input) {
        // Copy the client's input into an entity we can store.
        var category = new Category
        {
            Name = input.Name,
            Description = input.Description
        };

        // Track this entity as a new category.
        _context.Categories.Add(category);

        // Insert it into PostgreSQL.
        // The generated ID is then available in category.Id.
        await _context.SaveChangesAsync();

        // Choose the fields we return to the client.
        var dto = new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        };

        // Return HTTP 201 Created with the DTO as JSON.
        return StatusCode(201, dto);
    }

    // Handle PUT /api/categories/1, for example.'
    // {id:int} tak an integer ID from the URL.
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateCategory(int id, CategoryInputModel input) {
        // Find the category by its primary key
        // Returns null if no category has this ID.
        var category = await _context.Categories.FindAsync(id);

        if (category == null) {
            // HTTP 404: the requested category does not exist
            return NotFound();
        }

        // Replace its name and description with the client´s input
        // EF core track changes to the enitiy returned by FindAsync.
        category.Name = input.Name;
        category.Description = input.Description;

        // Write thsoe chnages to PostgresSQL.
        await _context.SaveChangesAsync();

        // HTTP 204: updaate succeeded, with no reponse body
        return NoContent();
    }

    // Handle DELETE /api/categories/1, for example..
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCategory(int id) {
        // Look up the category using its primary key 
        var category = await _context.Categories.FindAsync(id);

        if (category == null)
        {
            // HTTP 404: this category does not exist.
            return NotFound();
        }

        // Check whether any products belong to this category.
        // AnyAsync return true if atleast one matching product exsits.
        var hasProducts = await _context.Products.AnyAsync(Products => Products.CategoryId == id);

        if (hasProducts) {
            // HTTP 409: deleting this category conflicts with its products
            // Require the products to be moved or deleted first.
            return Conflict(
            "Cannot delete a category that contains products.");
        }

        // Mark the category for deletion.
        _context.Categories.Remove(category);

        // Execute The deletion in PostgresSQL.
        await _context.SaveChangesAsync();

        // HTTP 204: deletin succeded, with no reponse body.
        return NoContent();
    }
}
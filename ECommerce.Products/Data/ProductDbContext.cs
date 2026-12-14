// Gives us access to our product and category entity classes.
using ECommerce.Products.Entities;
// Gives us Ef core tools, including DBContext and Db set
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Products.Data;

// We create our class named productDbcontext that inherits from EF cores db context
public class ProductDbContext : DbContext
{
   // This constructor receives settings, such as which database to use
   // base(options) passes those settings to the parent DbContext class.
   public ProductDbContext(DbContextOptions<ProductDbContext> options) : base(options) {

    }

  // DbSet<Product> tell us the type 
  // Set<Product>() returns the context's DbSet for Product entities,
  // which we use to query, add, update, or delete products.
  public DbSet<Product> Products => Set<Product>();
  public DbSet<Category> Categories => Set<Category>();

}
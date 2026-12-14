using ECommerce.Products.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;

// Start preparing our web application.
var builder = WebApplication.CreateBuilder(args);

// Add services or register things app can provide
builder.Services.AddDbContext<ProductDbContext>(options => 
{
    // here we tell hwo to configure it
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    );
});
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
// Validate tokens intended for the Products API.
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority =
            $"https://{builder.Configuration["Auth0:Domain"]}/";

        options.Audience =
            builder.Configuration["Auth0:Audience"];

        options.MapInboundClaims = false;
    });

builder.Services.AddAuthorization();

// Create the configured app
var app = builder.Build();
// Apply existing migrations before accepting requests.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<ProductDbContext>();

    await context.Database.MigrateAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();


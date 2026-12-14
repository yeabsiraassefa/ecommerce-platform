using ECommerce.Orders.Data;
using Microsoft.EntityFrameworkCore;
using ECommerce.Orders.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);


builder.Configuration.AddUserSecrets<Program>(optional: true);
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
// Allow ASP.NET Core to supply OrderDbContext when requested.
builder.Services.AddDbContext<OrderDbContext>(options =>
{
    // Connect to PostgreSQL using our configured connection string.
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        postgresOptions =>
        {
            // Keep Orders' migration history separate from Products'.
            // This table records which Orders migrations were applied.
            postgresOptions.MigrationsHistoryTable(
                "__EFMigrationsHistory", "orders");
        });
});
// Configure the client used to call the Products API.
builder.Services.AddHttpClient<ProductCatalogClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Services:ProductsBaseUrl"]
        ?? throw new InvalidOperationException(
            "Products API URL is missing."));
});
// Provide one OrderService instance per HTTP request.
builder.Services.AddScoped<OrderService>();
// Validate incoming tokens intended for Orders.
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
// Supplies the service that requests Orders' outgoing M2M tokens.
builder.Services.AddHttpClient<Auth0TokenService>();

var app = builder.Build();
// Apply Orders' migrations before accepting requests.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<OrderDbContext>();

    await context.Database.MigrateAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.UseAuthentication();
app.UseAuthorization();

app.UseHttpsRedirection();


app.MapControllers();

app.Run();

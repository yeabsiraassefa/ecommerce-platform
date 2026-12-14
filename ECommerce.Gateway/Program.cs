using Microsoft.AspNetCore.Authentication.JwtBearer;
using ECommerce.Gateway.Services;

var builder = WebApplication.CreateBuilder(args);

// Load the credentials stored with dotnet user-secrets.
builder.Configuration.AddUserSecrets<Program>(optional: true);

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
// Register an HTTP client named "Products".
// The gateway will use it to send requests to the products API.
builder.Services.AddHttpClient("Products", client => {
    client.BaseAddress = new Uri(builder.Configuration["Services:ProductsBaseUrl"]
    ?? throw new InvalidOperationException(
            "Products API URL is missing."));
});
// Register another HTTP client for the Orders API.
builder.Services.AddHttpClient("Orders", client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Services:OrdersBaseUrl"]
        ?? throw new InvalidOperationException(
            "Orders API URL is missing."));
});
// Use Bearer tokens to identify callers.
builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options => {
            // Only trust tokens issued by our Auth0 tenant.
            // The middleware retrieves Auth0's public signing keys.
            options.Authority =
                $"https://{builder.Configuration["Auth0:Domain"]}/";

            // Which API is the token intended for? 
            // It reads https://ecommerce-gateway
            options.Audience =
                builder.Configuration["Auth0:Audience"];

            // Keep claim names as they appear in the token.
            options.MapInboundClaims = false;

        });
// Enable authorization rules such as [Authorize].
builder.Services.AddAuthorization();

// Provide Auth0TokrnService with an HTTP client
builder.Services.AddHttpClient<Auth0TokenService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// app.UseHttpsRedirection();
// First validate the token and identify the caller
app.UseAuthentication();

// Then check whether the caller may access the endpoint.
app.UseAuthorization();

app.MapControllers();

app.Run();

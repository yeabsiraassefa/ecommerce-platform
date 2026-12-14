using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using ECommerce.Orders.Models;

namespace ECommerce.Orders.Services;

// Handles HTTP communication with the Products API.
public class ProductCatalogClient
{
    private readonly HttpClient _httpClient;
    private readonly Auth0TokenService _tokenService;
    private readonly IConfiguration _configuration;

    // ASP.NET Core supplies these registered dependencies.
    public ProductCatalogClient(
        HttpClient httpClient,
        Auth0TokenService tokenService,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _tokenService = tokenService;
        _configuration = configuration;
    }

    public async Task<ProductDto?> GetProductAsync(
        int productId,
        ClaimsPrincipal user,
        CancellationToken cancellationToken)
    {
        // Identify the API we want to call.
        var audience = _configuration["Auth0:ProductsAudience"]
            ?? throw new InvalidOperationException(
                "Products audience is missing.");

        // Use Orders' credentials to request a Products token.
        // Carry the incoming user's name and email into that token.
        var accessToken = await _tokenService.GetTokenAsync(
            audience,
            user,
            cancellationToken);

        // Create the outgoing Products request.
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            $"api/products/{productId}");

        // Authenticate this request with the new M2M token.
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", accessToken);

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        // Authentication and server failures are not missing products.
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<ProductDto>(
            cancellationToken: cancellationToken);
    }
}
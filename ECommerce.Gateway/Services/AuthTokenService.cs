using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Json;


namespace ECommerce.Gateway.Services;

// gets a new token that Gateway can use to call Products or Orders
public class Auth0TokenService {
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    // ASP.NET core supplies the HTTP client and configuration.
    public Auth0TokenService (HttpClient httpClient, IConfiguration configuration) {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<string> GetTokenAsync (string audience, ClaimsPrincipal user, CancellationToken cancellationToken) {
         // Read Gateway's Auth0 settings
         // ClientId and ClientSecret come from local user secrets.
         var domain = _configuration["Auth0:Domain"]
             ?? throw new InvalidOperationException("Auth0 domain is missing.");

         var clientId = _configuration["Auth0:ClientId"]
            ?? throw new InvalidOperationException("M2M client ID is missing.");

         var clientSecret = _configuration["Auth0:ClientSecret"]
            ?? throw new InvalidOperationException("M2M client secret is missing.");

        // Build the request Auth0 expects
        var tokenRequest = new {
            // Use application credentials rather than a user login.
            grant_type = "client_credentials",
            client_id = clientId,
            client_secret = clientSecret,

            // Identifies the API this new token is intended for.
            audience = audience,

            // Accept the forwarded M2M claim or the original login claim.
            name = user.FindFirst("https://ecommerce/claims/name")?.Value
                ?? user.FindFirst("name")?.Value
                ?? "",
            email_address = user.FindFirst("email_address")?.Value ?? ""
        };

        // Send the request as JSON to Auth0's token endpoint.
        using var response = await _httpClient.PostAsJsonAsync( $"https://{domain}/oauth/token", tokenRequest, cancellationToken);

        // Stop if Auth0 rejects the request.
        response.EnsureSuccessStatusCode();

        // Read Auth0's JSON reponse
        using var document = await response.Content.ReadFromJsonAsync<JsonDocument>(cancellationToken: cancellationToken)
                            ?? throw new InvalidOperationException("Auth0 returned an empty response.");

        // Extract only the access token from the response.
        return document.RootElement
            .GetProperty("access_token")
            .GetString()
            ?? throw new InvalidOperationException(
                "Auth0 did not return an access token.");
    }
}
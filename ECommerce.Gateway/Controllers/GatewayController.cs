using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ECommerce.Gateway.Services;
using System.Net.Http.Headers;

namespace ECommerce.Gateway.Controllers;

// Require a successfully authenticated caller for every endpoint here.
[Authorize]
[ApiController]
public class GatewayController : ControllerBase {
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly Auth0TokenService _tokenService;
    private readonly IConfiguration _configuration;

    // The factory creates the named clients registered in program.cs
    public GatewayController(IHttpClientFactory httpClientFactory, Auth0TokenService tokenService, IConfiguration configuration) {
        _httpClientFactory = httpClientFactory;
        _tokenService = tokenService;
        _configuration = configuration;
    }

    // Match route such as /api/products, /api/products/1
    // and /api/orders/users/customer@example.com.
    // **path captures everything after the resource
    [Route("api/{resource}/{**path}")]
    [AcceptVerbs("GET", "POST", "PUT", "DELETE")]
    public async Task Forward(string resource, string? path) {

        // Choose the destination API based on the resource
        string clientName;

        // Look at respurce and choose the client
        switch (resource) {
            case "products":
            case "categories":
                clientName = "Products";
                break;
            
            case "orders":
                clientName = "Orders";
                break;

            default:
                Response.StatusCode = 404;
                return;
        }

        var client = _httpClientFactory.CreateClient(clientName);
        var targetPath = $"api/{resource}";

        if (!string.IsNullOrEmpty(path))
        {
            targetPath += $"/{path}";
        }

        targetPath += Request.QueryString.Value;

        // Preserve the incoming HTTP method.
        using var outgoingRequest = new HttpRequestMessage(
            new HttpMethod(Request.Method), targetPath);
        
        // Choose the audience mathcing the destination API.
        var audienceKey = clientName == "Products" 
            ? "Auth0:ProductsAudience" : 
            "Auth0:OrdersAudience";
        
        // Read the audience from configuration.
        var audience = _configuration[audienceKey]
            ?? throw new InvalidOperationException( "Destination API audience is missing.");

        // Request a new M2M token using gateway's credentials.
        // User contains the original caller's validated claims.
        var accessToken = await _tokenService.GetTokenAsync(audience, User, HttpContext.RequestAborted);

        // Attach the new token to the outgoing request.
        outgoingRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        // POST and PUT carry the JSON input to the destination API.
        if (HttpMethods.IsPost(Request.Method)
            || HttpMethods.IsPut(Request.Method))
        {
            outgoingRequest.Content = new StreamContent(Request.Body);

            if (!string.IsNullOrEmpty(Request.ContentType))
            {
                outgoingRequest.Content.Headers.TryAddWithoutValidation(
                    "Content-Type", Request.ContentType);
            }
        }

        // Send the request and wait for the destination's response.
        using var downstreamResponse = await client.SendAsync(
            outgoingRequest, HttpContext.RequestAborted);

        // Return the same status, such as 200, 201, 400 or 404.
        Response.StatusCode = (int)downstreamResponse.StatusCode;

        // Preserve the response's content type, usually JSON.
        if (downstreamResponse.Content.Headers.ContentType != null)
        {
            Response.ContentType =
                downstreamResponse.Content.Headers.ContentType.ToString();
        }

        // For newly created resources, keep Location pointing
        // through the Gateway rather than directly to an internal API.
        var location = downstreamResponse.Headers.Location;

        if (location != null)
        {
            Response.Headers["Location"] = location.IsAbsoluteUri
                ? location.PathAndQuery
                : location.ToString();
        }

        // Copy the response body back to the caller.
        // A 204 response has no body.
        if (Response.StatusCode != StatusCodes.Status204NoContent)
        {
            await downstreamResponse.Content.CopyToAsync(
                Response.Body, HttpContext.RequestAborted);
        }
    }
}
    

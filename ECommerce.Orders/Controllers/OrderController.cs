using ECommerce.Orders.Data;
using ECommerce.Orders.Entities;
using ECommerce.Orders.Models;
using ECommerce.Orders.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace ECommerce.Orders.Controllers;

[Authorize]
[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly OrderService _orderService;
    private readonly OrderDbContext _context;

    // ASP.NET Core supplies the service and database context.
    public OrdersController(
        OrderService orderService,
        OrderDbContext context)
    {
        _orderService = orderService;
        _context = context;
    }

    // POST /api/orders: create an order.
    [HttpPost]
    public async Task<ActionResult<OrderDto>> CreateOrder(
        OrderInputModel input)
    {
        // Let the service look up products, calculate and save.
        var order = await _orderService.CreateOrderAsync(input, User, HttpContext.RequestAborted);

        if (order == null)
        {
            return BadRequest("One or more products do not exist.");
        }

        // Return 201 with the order details and its GET URL.
        return CreatedAtAction(
            nameof(GetOrder),
            new { id = order.Id },
            ToDto(order));
    }

    // GET /api/orders/1: retrieve one order.
    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetOrder(int id)
    {
        var order = await _context.Orders
            // Load the order's item rows along with the order.
            .Include(order => order.Items)
            // This is a read-only request, so change tracking isn't needed.
            .AsNoTracking()
            // Return the matching order, or null if none exists.
            .FirstOrDefaultAsync(order => order.Id == id);

        if (order == null)
        {
            return NotFound();
        }

        return Ok(ToDto(order));
    }

    // GET /api/orders: return a summary of every order.
    [HttpGet]
    public async Task<ActionResult<List<OrderSummaryDto>>> GetOrders()
    {
        var orders = await _context.Orders
            // Show the newest orders first.
            .OrderByDescending(order => order.CreatedAt)
            // Select only the fields needed for the summary.
            .Select(order => new OrderSummaryDto
            {
                Id = order.Id,
                EmailAddress = order.EmailAddress,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                CreatedAt = order.CreatedAt
            })
            // Execute the database query.
            .ToListAsync();

        return Ok(orders);
    }

    // GET /api/orders/users/customer@example.com
    [HttpGet("users/{username}")]
    public async Task<ActionResult<List<UserOrderSummaryDto>>> GetUserOrders(
        string username)
    {
        var orders = await _context.Orders
            // Only include orders matching this customer's email.
            .Where(order => order.EmailAddress == username)
            .OrderByDescending(order => order.CreatedAt)
            .Select(order => new UserOrderSummaryDto
            {
                Id = order.Id,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                CreatedAt = order.CreatedAt
            })
            .ToListAsync();

        // Return an empty list if this user has no orders.
        return Ok(orders);
    }

    // A helper used by both endpoints to create the response DTO.
    // It is private, so it isn't exposed as an API endpoint.
    private static OrderDto ToDto(Order order)
    {
        return new OrderDto
        {
            Id = order.Id,
            EmailAddress = order.EmailAddress,
            TotalAmount = order.TotalAmount,
            Status = order.Status,
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt,

            // Convert each OrderItem entity into an OrderItemDto.
            Items = order.Items.Select(item => new OrderItemDto
            {
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            }).ToList(),

            ShippingAddress = new ShippingAddressDto
            {
                Street = order.ShippingAddress.Street,
                City = order.ShippingAddress.City,
                State = order.ShippingAddress.State,
                ZipCode = order.ShippingAddress.ZipCode,
                Country = order.ShippingAddress.Country
            }
        };
    }
}

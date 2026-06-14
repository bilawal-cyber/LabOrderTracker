using FluentValidation;
using LabOrdersApi.DTOs;
using LabOrdersApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace LabOrdersApi.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;
    private readonly IValidator<CreateOrderRequest> _validator;

    public OrdersController(IOrderService service, IValidator<CreateOrderRequest> validator)
    {
        _service = service;
        _validator = validator;
    }

    // POST /api/orders
    [HttpPost]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        var validation = await _validator.ValidateAsync(request);

        if (!validation.IsValid)
        {
            var errors = validation.Errors
                .GroupBy(e => e.PropertyName.ToLower())
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray()
                );

            return BadRequest(ApiResponse<object>.Fail(errors));
        }

        var result = await _service.CreateOrderAsync(request);
        return CreatedAtAction(nameof(GetOrders), ApiResponse<OrderResponse>.Ok(result));
    }

    // GET /api/orders?priority=high
    [HttpGet]
    public async Task<IActionResult> GetOrders([FromQuery] string? priority)
    {
        var orders = await _service.GetOrdersAsync(priority);
        return Ok(ApiResponse<IEnumerable<OrderResponse>>.Ok(orders));
    }
}
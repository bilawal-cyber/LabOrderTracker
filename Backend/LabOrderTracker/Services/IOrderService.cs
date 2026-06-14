using LabOrdersApi.DTOs;
using LabOrdersApi.Models;

namespace LabOrdersApi.Services;

public interface IOrderService
{
    Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request);
    Task<IEnumerable<OrderResponse>> GetOrdersAsync(string? priorityFilter);
}
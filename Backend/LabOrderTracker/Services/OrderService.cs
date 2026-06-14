using LabOrdersApi.DTOs;
using LabOrdersApi.Models;
using LabOrdersApi.Repositories;

namespace LabOrdersApi.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repository;

    public OrderService(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request)
    {
        var order = new LabOrder
        {
            PatientName = request.PatientName!,
            TestType = ParseTestType(request.TestType!),
            Priority = Enum.Parse<Priority>(request.Priority!, ignoreCase: true),
            CollectionDate = DateTime.Parse(request.CollectionDate!)
        };

        var saved = await _repository.AddAsync(order);
        return MapToResponse(saved);
    }

    public async Task<IEnumerable<OrderResponse>> GetOrdersAsync(string? priorityFilter)
    {
        Priority? filter = null;

        if (!string.IsNullOrWhiteSpace(priorityFilter) &&
            priorityFilter.Equals("high", StringComparison.OrdinalIgnoreCase))
        {
            filter = Priority.STAT;
        }

        var orders = await _repository.GetAllAsync(filter);
        return orders.Select(MapToResponse);
    }

    private static TestType ParseTestType(string value) =>
        value.ToLower() switch
        {
            "cbc" => TestType.CBC,
            "bmp" => TestType.BMP,
            "lipid panel" => TestType.LipidPanel,
            "ua" => TestType.UA,
            _ => throw new ArgumentException($"Invalid test type: {value}")
        };

    private static string FormatTestType(TestType t) =>
        t switch
        {
            TestType.LipidPanel => "Lipid Panel",
            _ => t.ToString()
        };

    private static OrderResponse MapToResponse(LabOrder order) => new()
    {
        Id = order.Id,
        PatientName = order.PatientName,
        TestType = FormatTestType(order.TestType),
        Priority = order.Priority.ToString(),
        CollectionDate = order.CollectionDate,
        CreatedAt = order.CreatedAt
    };
}
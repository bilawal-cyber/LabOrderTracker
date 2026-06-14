using LabOrdersApi.Models;

namespace LabOrdersApi.Repositories;

public class InMemoryOrderRepository : IOrderRepository
{
    // Thread-safe in-memory storage.
    private readonly List<LabOrder> _orders = new();
    private readonly SemaphoreSlim _lock = new(1, 1);

    public async Task<LabOrder> AddAsync(LabOrder order)
    {
        await _lock.WaitAsync();
        try
        {
            _orders.Add(order);
            return order;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<IEnumerable<LabOrder>> GetAllAsync(Priority? filterPriority = null)
    {
        await _lock.WaitAsync();
        try
        {
            var query = _orders.AsEnumerable();

            if (filterPriority.HasValue)
                query = query.Where(o => o.Priority == filterPriority.Value);

            return query
                .OrderByDescending(o => o.CollectionDate)
                .ToList();
        }
        finally
        {
            _lock.Release();
        }
    }
}
using LabOrdersApi.Models;

namespace LabOrdersApi.Repositories;

public interface IOrderRepository
{
    Task<LabOrder> AddAsync(LabOrder order);
    Task<IEnumerable<LabOrder>> GetAllAsync(Priority? filterPriority = null);
}
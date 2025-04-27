using DTO;

namespace Backend.Services.Application;

public interface IOrderService : ICRUDService<OrderDTO>
{
    public Task<List<OrderDTO>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
}
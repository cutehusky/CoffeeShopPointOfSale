using Microsoft.EntityFrameworkCore;

namespace Backend.Services.Application;

public class OrderService: EntityFrameworkService, IRepository<OrderService>
{

    public OrderService(AppDbContext appDbContext) : base(appDbContext)
    {
    }

    public Task<bool> Add(OrderService value)
    {
        throw new NotImplementedException();
    }

    public Task<List<OrderService>> GetAll(int offset, int limit)
    {
        throw new NotImplementedException();
    }

    public Task<OrderService?> GetById(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> Update(OrderService newValue)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteById(Guid id)
    {
        throw new NotImplementedException();
    }
}
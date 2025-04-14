using Backend.Models;
using Backend.Models.DTOMapping;
using DTO;
using Microsoft.EntityFrameworkCore;
using OrderStatus = DTO.OrderStatus;

namespace Backend.Services.Application;

public class OrderService : EntityFrameworkService, IRepository<OrderDTO>
{
    public OrderService(AppDbContext appDbContext) : base(appDbContext)
    {
    }

    public async Task<bool> Add(OrderDTO value)
    {
        try
        {
            await AppDbContext.Orders.AddAsync(
                new OrderDTOMapper().ConvertFrom(value));
            var rowAffected = await AppDbContext.SaveChangesAsync();
            return rowAffected != 0;
        }
        catch (Exception e)
        {
            Console.WriteLine(e.InnerException);
            return false;
        }
    }

    public async Task<List<OrderDTO>> GetAll(int offset, int limit)
    {
        if (offset < 0)
            offset = 0;
        if (limit <= 0)
            return await AppDbContext.Orders.AsNoTracking()
                .OrderByDescending(o => o.CreatedAt)
                .Include(order => order.OrderDetails)
                .ThenInclude(detail => detail.Product)
                .Include(order => order.AppliedVoucher)
                .OrderByDescending(order => order.UpdatedAt)
                .Select(order =>
                new OrderDTOMapper().ConvertTo(order)).ToListAsync();

        return await AppDbContext.Orders.AsNoTracking()
            .OrderByDescending(o => o.CreatedAt)
            .Include(order => order.OrderDetails)
            .ThenInclude(detail => detail.Product)
            .Include(order  => order.AppliedVoucher)
            .OrderByDescending(order => order.UpdatedAt)
            .Select(order => new OrderDTOMapper().ConvertTo(order))
            .Skip(offset)
            .Take(limit)
            .ToListAsync();
    }

    public async Task<OrderDTO?> GetById(Guid id)
    {
        return await AppDbContext.Orders
            .Where(order => order.OrderId == id)
            .Include(order => order.OrderDetails)
            .ThenInclude(detail => detail.Product)
            .Include(order => order.AppliedVoucher)
            .Select(order => new OrderDTOMapper().ConvertTo(order))
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }

    public async Task<List<OrderDTO>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await AppDbContext.Orders
            .Where(order => order.CreatedAt >= startDate && order.CreatedAt <= endDate && order.Status.Equals(OrderStatus.Completed))
            .Include(order => order.OrderDetails)
            .ThenInclude(detail => detail.Product)
            .Include(order => order.AppliedVoucher)
            .Select(order => new OrderDTOMapper().ConvertTo(order))
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<bool> Update(OrderDTO newValue)
    {
        var target = await AppDbContext.Orders
            .Where(order => newValue.OrderId == order.OrderId)
            .Include(order => order.OrderDetails)
            .Include(order =>  order.AppliedVoucher)
            .FirstOrDefaultAsync();

        if (target == null)
        {
            return false;
        }

        new OrderDTOMapper().CopyFrom(target, newValue);
        var rowAffected = await AppDbContext.SaveChangesAsync();
        return rowAffected != 0;
    }

    public async Task<bool> DeleteById(Guid id)
    {
        var rowAffected = await AppDbContext.Orders
            .Where(order => order.OrderId == id)
            .ExecuteDeleteAsync();
        return rowAffected != 0;
    }

    public Task<int> Count()
    {
        return AppDbContext.Orders.CountAsync();
    }
}

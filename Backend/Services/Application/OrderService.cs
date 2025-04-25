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

    public async Task<List<OrderDTO>> GetAll(int offset, int limit, int filter)
    {
        if (offset < 0)
            offset = 0;
        var query = AppDbContext.Orders.AsNoTracking();
        var orderStatusFilter = (OrderStatusFilter)filter;
        query = orderStatusFilter switch
        {
            OrderStatusFilter.Pending => query.Where(order => order.Status == Models.OrderStatus.Pending),
            OrderStatusFilter.Completed => query.Where(order => order.Status == Models.OrderStatus.Completed),
            OrderStatusFilter.Canceled => query.Where(order => order.Status == Models.OrderStatus.Canceled),
            OrderStatusFilter.Processing => query.Where(order => order.Status == Models.OrderStatus.Processing),
            _ => query
        };
        var selectQuery = query
            .Include(order => order.OrderDetails)
            .ThenInclude(detail => detail.Product)
            .Include(order => order.AppliedVoucher)
            .OrderByDescending(order => order.UpdatedAt)
            .Select(order => new OrderDTOMapper().ConvertTo(order));
        
        if (limit <= 0)
            return await selectQuery.ToListAsync();

        return await selectQuery.Skip(offset)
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
        Console.WriteLine("Order - " + "Start: " + startDate + " End: " + endDate);

        return await AppDbContext.Orders
            .Where(order => order.CreatedAt >= startDate && order.CreatedAt <= endDate && (int)order.Status == (int)OrderStatus.Completed)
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
        
        switch (target.Status)
        {
            case Models.OrderStatus.Completed or Models.OrderStatus.Canceled:
                return false;
            case Models.OrderStatus.Pending when newValue.Status == OrderStatus.Processing:
            {
                if (newValue.OrderDetails == null || newValue.OrderDetails.Count == 0)
                    return false;
                if (newValue.AppliedVoucherId != null)
                {
                    var voucher = await AppDbContext.Vouchers
                        .Where(v => v.VoucherId == newValue.AppliedVoucherId)
                        .FirstOrDefaultAsync();
                    if (voucher != null) // TODO: Validate voucher
                        voucher.UsedCount++;
                }
                
                // TODO: Validate discount of sale promotion and voucher
                
                new OrderDTOMapper().CopyFrom(target, newValue);
                foreach (var orderDetail in target.OrderDetails)
                {
                    var product = await AppDbContext.Products
                        .Where(p => p.ProductId == orderDetail.ProductId)
                        .Include(p => p.ProductIngredients)
                        .ThenInclude(pd=> pd.Ingredient)
                        .FirstOrDefaultAsync();
                    foreach (var ingredient in product!.ProductIngredients)
                        ingredient.Ingredient!.Quantity -= ingredient.Quantity * orderDetail.Quantity;
                }
                var rowAffected = await AppDbContext.SaveChangesAsync();
                return rowAffected != 0;
            }
            case Models.OrderStatus.Processing when
                newValue.Status == OrderStatus.Completed:
            case Models.OrderStatus.Processing when
                newValue.Status == OrderStatus.Canceled:
            {
                new OrderDTOMapper().CopyFrom(target, newValue);
                var rowAffected = await AppDbContext.SaveChangesAsync();
                return rowAffected != 0;
            }
            default:
                return false;
        }
    }

    public async Task<bool> DeleteById(Guid id)
    {
        var rowAffected = await AppDbContext.Orders
            .Where(order => order.OrderId == id)
            .ExecuteDeleteAsync();
        return rowAffected != 0;
    }

    public Task<int> Count(int filter)
    {
        var query = AppDbContext.Orders.AsNoTracking();
        var orderStatusFilter = (OrderStatusFilter)filter;
        query = orderStatusFilter switch
        {
            OrderStatusFilter.Pending => query.Where(order => order.Status == Models.OrderStatus.Pending),
            OrderStatusFilter.Completed => query.Where(order => order.Status == Models.OrderStatus.Completed),
            OrderStatusFilter.Canceled => query.Where(order => order.Status == Models.OrderStatus.Canceled),
            OrderStatusFilter.Processing => query.Where(order => order.Status == Models.OrderStatus.Processing),
            _ => query
        };
        return query.CountAsync();
    }
}

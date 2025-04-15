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
            float discount = 0;
            var totalPriceBeforeTax = value.OrderDetails?.Sum(od => od.Price * od.Quantity) ?? 0;
            if (value.AppliedVoucherId != null)
            {
                var voucher = await AppDbContext.Vouchers
                    .Where(v => v.VoucherId == value.AppliedVoucherId)
                    .FirstOrDefaultAsync();
                if (voucher != null)
                {
                    if (voucher.ExpirationDate < DateTime.Now || 
                        voucher.StartDate > DateTime.Now ||
                        (voucher.IsUnlimited == false && voucher.UsedCount >= voucher.MaxUseCount))
                    {
                        return false;
                    }
                    if (voucher.DiscountAmount > 0)
                    {
                        discount += voucher.DiscountAmount;
                    }
                    if (voucher.DiscountPercent > 0)
                    {
                        discount += totalPriceBeforeTax * voucher.DiscountPercent / 100;
                    }

                    voucher.UsedCount++;
                }
            }
            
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

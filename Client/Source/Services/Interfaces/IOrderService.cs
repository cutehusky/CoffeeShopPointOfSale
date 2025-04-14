using DTO;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace CoffeeShopPointOfSale.Services.Interfaces;

public interface IOrderService: IRepository<OrderDTO>
{
    Task<Tuple<List<OrderDTO>, int>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
}
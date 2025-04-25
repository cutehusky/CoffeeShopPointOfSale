using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DTO;

namespace CoffeeShopPointOfSale.Services.Interfaces;

public interface IProductService: IRepository<ProductDTO>, IFileStorage
{
    Task<List<ChartDataInt>> CountByDateRangeAsync(DateTime startDate, DateTime endDate, int limit, int offset);
    Task<List<ChartDataFloat>> TotalByDateRangeAsync(DateTime startDate, DateTime endDate, int limit, int offset);
    
    Task<List<ChartDataFloat>> PercentageOfCountByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<List<ChartDataFloat>> PercentageOfTotalByDateRangeAsync(DateTime startDate, DateTime endDate);
    
    Task<List<ChartDataInt>> CountProductByDateRangeAsync(Guid productId, DateTime startDate, DateTime endDate, TimeRange timeRange);
    Task<List<ChartDataFloat>> TotalProductByDateRangeAsync(Guid productId, DateTime startDate, DateTime endDate, TimeRange timeRange);


}
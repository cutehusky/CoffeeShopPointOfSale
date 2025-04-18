using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DTO;

namespace CoffeeShopPointOfSale.Services.Interfaces;

public interface IProductService: IRepository<ProductDTO>, IFileStorage
{
    Task<Tuple<List<ProductAndCount>, int>> CountByDateRangeAsync(DateTime startDate, DateTime endDate, int limit, int offset);
    Task<Tuple<List<ProductAndTotal>, int>> TotalByDateRangeAsync(DateTime startDate, DateTime endDate, int limit, int offset);
    
    Task<Tuple<List<ProductAndPercentage>, int>> PercentageOfCountByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<Tuple<List<ProductAndPercentage>, int>> PercentageOfTotalByDateRangeAsync(DateTime startDate, DateTime endDate);
    
    Task<Tuple<List<ProductAndCountPerDate>, int>> CountProductByDateRangeAsync(Guid productId, DateTime startDate, DateTime endDate, TimeRange timeRange);
    Task<Tuple<List<ProductAndTotalPerDate>, int>> TotalProductByDateRangeAsync(Guid productId, DateTime startDate, DateTime endDate, TimeRange timeRange);


}
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DTO;

namespace CoffeeShopPointOfSale.Services.Interfaces;

public interface IProductService: IRepository<ProductDTO>, IFileStorage
{
    Task<Tuple<List<ProductAndCount>, int>> CountByDateRangeAsync(DateTime startDate, DateTime endDate, int limit, int offset);
    Task<Tuple<List<ProductAndTotal>, int>> TotalByDateRangeAsync(DateTime startDate, DateTime endDate, int limit, int offset);
}
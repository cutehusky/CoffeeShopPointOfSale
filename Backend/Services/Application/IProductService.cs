using Backend.Models.DTOs;
using DTO;

namespace Backend.Services.Application;

public interface IProductService: ICRUDService<ProductDTO>
{
    public Task<Stream?> GetImage(string fileName);
    public Task<bool> AddImage(FileUpload fileUpload);

    public Task<List<ChartDataInt>> CountByDateRangeAsync(DateTime start, DateTime end, int offset, int limit);

    public Task<List<ChartDataFloat>> TotalByDateRangeAsync(DateTime start, DateTime end, int offset, int limit);
    public Task<List<ChartDataFloat>> PercentageOfTotalByDateRangeAsync(DateTime start, DateTime end);

    public Task<List<ChartDataFloat>> PercentageOfCountByDateRangeAsync(DateTime start, DateTime end);

    public Task<List<ChartDataInt>> CountProductByDateRangeAsync(
        Guid productId, DateTime start, DateTime end, TimeRange timeRange);

    public Task<List<ChartDataFloat>> TotalProductByDateRangeAsync(
        Guid productId, DateTime start, DateTime end, TimeRange timeRange);
}
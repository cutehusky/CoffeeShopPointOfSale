using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.MockServices;

public class MockProductService: IProductService
{
    public Task<bool> Add(ProductDTO value)
    {
        throw new NotImplementedException();
    }

    public Task<Tuple<List<ProductDTO>, int>> GetAll(int offset, int limit, int filter)
    {
        throw new System.NotImplementedException();
    }

    public Task<ProductDTO?> GetById(Guid id)
    {
        throw new System.NotImplementedException();
    }

    public Task<bool> Update(ProductDTO newValue)
    {
        throw new System.NotImplementedException();
    }

    public Task<bool> DeleteById(Guid id)
    {
        throw new System.NotImplementedException();
    }

    public Task<bool> UploadFileAsync(Guid id, string path, string fileName, Stream stream)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteFileAsync(string fileName)
    {
        throw new NotImplementedException();
    }

    public Task<Stream?> GetFileAsync(string filePath)
    {
        throw new NotImplementedException();
    }

    public Task<bool> FileExistsAsync(string fileName)
    {
        throw new NotImplementedException();
    }

    public Task<Tuple<List<ProductAndCount>, int>> CountByDateRangeAsync(DateTime startDate, DateTime endDate, int limit, int offset)
    {
        throw new NotImplementedException();
    }

    public Task<Tuple<List<ProductAndTotal>, int>> TotalByDateRangeAsync(DateTime startDate, DateTime endDate, int limit, int offset)
    {
        throw new NotImplementedException();
    }

    public Task<Tuple<List<ProductAndPercentage>, int>> PercentageOfCountByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        throw new NotImplementedException();
    }

    public Task<Tuple<List<ProductAndPercentage>, int>> PercentageOfTotalByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        throw new NotImplementedException();
    }

    public Task<Tuple<List<ProductAndCountPerDate>, int>> CountProductByDateRangeAsync(Guid productId, DateTime startDate, DateTime endDate, TimeRange timeRange)
    {
        throw new NotImplementedException();
    }

    public Task<Tuple<List<ProductAndTotalPerDate>, int>> TotalProductByDateRangeAsync(Guid productId, DateTime startDate, DateTime endDate, TimeRange timeRange)
    {
        throw new NotImplementedException();
    }
}
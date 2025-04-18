using Backend.Models;
using Backend.Models.DTOMapping;
using Backend.Models.DTOs;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services.Application;

public class ProductService : EntityFrameworkService, IRepository<ProductDTO>
{
    private readonly IFileStorage _fileStorage;
    public ProductService(AppDbContext appDbContext, IFileStorage fileStorage) : base(appDbContext)
    {
        _fileStorage = fileStorage;
    }

    public async Task<bool> Add(ProductDTO value)
    {
        try
        {
            await AppDbContext.Products.AddAsync(
                new ProductDTOMapper().ConvertFrom(value));
            var rowAffected = await AppDbContext.SaveChangesAsync();
            return rowAffected != 0;
        }
        catch (Exception e)
        {
            Console.WriteLine(e.InnerException);
            return false;
        }
    }

    public async Task<List<ProductDTO>> GetAll(int offset, int limit, int filter)
    {
        if (offset < 0)
            offset = 0;
        IQueryable<Product> query = AppDbContext.Products.AsNoTracking()
            .Include(product => product.ProductIngredients)
            .ThenInclude(pi => pi.Ingredient)
            .Include(product => product.ProductDevices)
            .ThenInclude(pd => pd.Device);
            
        var productStatusFilter = (ProductStatusFilter)filter;
        query = productStatusFilter switch
        {
            ProductStatusFilter.Available => query.Where(
                product => product.ProductIngredients.All(pi => pi.Ingredient!.Quantity - pi.Quantity > 0) 
                && product.ProductDevices.All(d => d.Device!.DeviceStatus == Models.DeviceStatus.Active)),
            ProductStatusFilter.Unavailable => query.Where(
                product => product.ProductIngredients.Any(pi => pi.Quantity <= 0)
                || product.ProductDevices.Any(d => d.Device!.DeviceStatus == Models.DeviceStatus.Inactive)),
            _ => query
        };
        
        var selectQuery = query
            .OrderByDescending(product => product.UpdatedAt)
            .Select(product => new ProductDTOMapper().ConvertTo(product));
        
        if (limit <= 0)
            return await selectQuery
                .ToListAsync();

        return await selectQuery
            .Skip(offset)
            .Take(limit)
            .ToListAsync();
    }

    public async Task<ProductDTO?> GetById(Guid id)
    {
        return await AppDbContext.Products
            .Where(p => p.ProductId == id)
            .Include(p => p.ProductIngredients)
            .ThenInclude(pi => pi.Ingredient)
            .Include(p => p.ProductDevices)
            .ThenInclude(pd => pd.Device)
            .Select(p => new ProductDTOMapper().ConvertTo(p))
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }

    public async Task<bool> Update(ProductDTO newValue)
    {
        var target = await AppDbContext.Products
            .Where(p => newValue.ProductId == p.ProductId)
            .Include(p => p.ProductIngredients)
            .Include(p => p.ProductDevices)
            .FirstOrDefaultAsync();

        if (target == null)
        {
            return false;
        }

        new ProductDTOMapper().CopyFrom(target, newValue);
        var rowAffected = await AppDbContext.SaveChangesAsync();
        return rowAffected != 0;
    }

    public async Task<bool> DeleteById(Guid id)
    {
        var rowAffected = await AppDbContext.Products
            .Where(p => p.ProductId == id)
            .ExecuteDeleteAsync();
        return rowAffected != 0;
    }

    public Task<int> Count(int filter)
    {
        var query = AppDbContext.Products
            .Include(p => p.ProductIngredients)
            .ThenInclude(pi => pi.Ingredient)
            .Include(p => p.ProductDevices)
            .ThenInclude(pd => pd.Device)
            .AsNoTracking();
        var productStatusFilter = (ProductStatusFilter)filter;
        query = productStatusFilter switch
        {
            ProductStatusFilter.Available => query.Where(
                product => product.ProductIngredients.All(pi => pi.Ingredient!.Quantity - pi.Quantity > 0) 
                           && product.ProductDevices.All(d => d.Device!.DeviceStatus == Models.DeviceStatus.Active)),
            ProductStatusFilter.Unavailable => query.Where(
                product => product.ProductIngredients.Any(pi => pi.Quantity <= 0)
                           || product.ProductDevices.Any(d => d.Device!.DeviceStatus == Models.DeviceStatus.Inactive)),
            _ => query
        };
        return query.CountAsync();
    }
    
    public async Task<Stream?> GetImage(string fileName)
    {
        if (!(await _fileStorage.FileExistsAsync(fileName)))
        {
            return null;
        }
        var stream = await _fileStorage.GetFileAsync(fileName);
        return stream;
    }

    public async Task<bool> AddImage(FileUpload fileUpload)
    {
        var product = await AppDbContext.Products
            .Where(p => p.ProductId == fileUpload.Id)
            .FirstOrDefaultAsync();

        if (product == null)
        {
            Console.WriteLine("Product not found");
            return false;
        }
        Console.WriteLine(fileUpload.File.Length);
        var filePath = await _fileStorage.SaveFileAsync(fileUpload.File.FileName, 
            fileUpload.Path, fileUpload.File.OpenReadStream(), fileUpload.File.ContentType);
        if (filePath == "")
        {
            return false;
        }
        product.ImageUrl = filePath;
        var rowAffected = await AppDbContext.SaveChangesAsync();
        return rowAffected != 0;
    }

    public async Task<List<ProductAndCount>> CountByDateRangeAsync(DateTime start, DateTime end, int offset, int limit)
    {
        if (offset < 0)
            offset = 0;
        Console.WriteLine("Start: " + start + " End: " + end + " Offset: " + offset + " Limit: " + limit);
        var query = AppDbContext.OrderDetails
            .Include(od => od.Product)
            .Include(od => od.Order)
            .Where(order => order.Order!.CreatedAt >= start && order.Order!.CreatedAt <= end)
            .GroupBy(order => order.Product)
            .Select(group => new ProductAndCount()
            {
                Name = group.Key!.Name,
                Quantity = group.Sum(order => order.Quantity)
            })
            .OrderByDescending(pc => pc.Quantity);
        if (limit <= 0)
        {
            return await query.ToListAsync();
        }
        
        return await query.Skip(offset).Take(limit).ToListAsync();
    }
    
    public async Task<List<ProductAndTotal>> TotalByDateRangeAsync(DateTime start, DateTime end, int offset, int limit)
    {
        if (offset < 0)
            offset = 0;
        var query = AppDbContext.OrderDetails
            .Include(od => od.Product)
            .Include(od => od.Order)
            .Where(order => order.Order!.CreatedAt >= start && order.Order!.CreatedAt <= end)
            .GroupBy(order => order.Product)
            .Select(group => new ProductAndTotal()
            {
                Name = group.Key!.Name,
                Total = group.Sum(order => order.Quantity * order.Price)
            })
            .OrderByDescending(pc => pc.Total);
        if (limit <= 0)
        {
            return await query.ToListAsync();
        }
        
        return await query.Skip(offset).Take(limit).ToListAsync();
    }
    
    public async Task<List<ProductAndPercentage>> PercentageOfTotalByDateRangeAsync(DateTime start, DateTime end)
    {
        var total = await AppDbContext.OrderDetails
            .Include(od => od.Product)
            .Include(od => od.Order)
            .Where(order => order.Order!.CreatedAt >= start && order.Order!.CreatedAt <= end)
            .SumAsync(order => order.Quantity * order.Price);
        
        var query = AppDbContext.OrderDetails
            .Include(od => od.Product)
            .Include(od => od.Order)
            .Where(order => order.Order!.CreatedAt >= start && order.Order!.CreatedAt <= end)
            .GroupBy(order => order.Product)
            .Select(group => new ProductAndPercentage()
            {
                Name = group.Key!.Name,
                Percentage = group.Sum(order => order.Quantity * order.Price) / total * 100
            })
            .OrderByDescending(pc => pc.Percentage);
        
        return await query.ToListAsync();
    }
    
    public async Task<List<ProductAndPercentage>> PercentageOfCountByDateRangeAsync(DateTime start, DateTime end)
    {
        float total = await AppDbContext.OrderDetails
            .Include(od => od.Product)
            .Include(od => od.Order)
            .Where(order => order.Order!.CreatedAt >= start && order.Order!.CreatedAt <= end)
            .SumAsync(order => order.Quantity);
        
        var query = AppDbContext.OrderDetails
            .Include(od => od.Product)
            .Include(od => od.Order)
            .Where(order => order.Order!.CreatedAt >= start && order.Order!.CreatedAt <= end)
            .GroupBy(order => order.Product)
            .Select(group => new ProductAndPercentage()
            {
                Name = group.Key!.Name,
                Percentage = group.Sum(order => order.Quantity) / total * 100
            })
            .OrderByDescending(pc => pc.Percentage);
        
        return await query.ToListAsync();
    }
    
    public async Task<List<ProductAndCountPerDate>> CountProductByDateRangeAsync(
        Guid productId, DateTime start, DateTime end, TimeRange timeRange)
    {
        var query = AppDbContext.OrderDetails
            .Include(od => od.Product)
            .Include(od => od.Order)
            .Where(order => order.Product!.ProductId == productId); // TODO: Add date range filter 
            //.Where(order => order.Order!.CreatedAt >= start && order.Order!.CreatedAt <= end
            //                                                && order.Product!.ProductId == productId);
        switch (timeRange)
        {
            case TimeRange.Daily:
            {
                var selectQuery = query
                    .GroupBy(order => new
                    {
                        date = order.Order!.CreatedAt.Date
                    })
                    .Select(group => new ProductAndCountPerDate()
                    {
                        Quantity = group.Sum(order => order.Quantity),
                        Date = group.Key.date,
                        TimeRange = TimeRange.Daily
                    });
                return await selectQuery.ToListAsync();
            }
            case TimeRange.Weekly:
            {
                var selectQuery = query.GroupBy(x => new
                    {
                        Year = x.Order!.CreatedAt.Year,
                        Week = (x.Order!.CreatedAt.DayOfYear - 1) / 7 + 1
                    })
                    .Select(group => new ProductAndCountPerDate()
                    {
                        Quantity = group.Sum(order => order.Quantity),
                        TimeRange = TimeRange.Weekly,
                        Week = group.Key.Week,
                        Year = group.Key.Year,
                    });
                return await selectQuery.ToListAsync();
            }
            case TimeRange.Monthly:
            {
                var selectQuery = query.GroupBy(x => new
                {
                    Year = x.Order!.CreatedAt.Year,
                    Month = x.Order!.CreatedAt.Month
                }).Select(group => new ProductAndCountPerDate()
                {
                    Quantity = group.Sum(order => order.Quantity),
                    TimeRange = TimeRange.Monthly,
                    Month = group.Key.Month,
                    Year = group.Key.Year,
                });
                return await selectQuery.ToListAsync();
            }
            case TimeRange.Quarterly:
            {
                var selectQuery = query.GroupBy(x => new
                {
                    Year = x.Order!.CreatedAt.Year,
                    Quarter = ((x.Order!.CreatedAt.Month - 1) / 3) + 1
                }).Select(group => new ProductAndCountPerDate()
                {
                    Quantity = group.Sum(order => order.Quantity),
                    TimeRange = TimeRange.Quarterly,
                    Quarter = group.Key.Quarter,
                    Year = group.Key.Year,
                });
                return await selectQuery.ToListAsync();
            }
            case TimeRange.Yearly:
            {
                var selectQuery = query.GroupBy(order => new
                {
                    Year = order.Order!.CreatedAt.Year
                }).Select(group => new ProductAndCountPerDate()
                {
                    Quantity = group.Sum(order => order.Quantity),
                    TimeRange = TimeRange.Yearly,
                    Year = group.Key.Year,
                });
                return await selectQuery.ToListAsync();
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(timeRange), timeRange, null);
        }
    }
    
    public async Task<List<ProductAndTotalPerDate>> TotalProductByDateRangeAsync(
        Guid productId, DateTime start, DateTime end, TimeRange timeRange)
    {
        
        var query = AppDbContext.OrderDetails
            .Include(od => od.Product)
            .Include(od => od.Order)
            .Where(order => order.Product!.ProductId == productId); // TODO: Add date range filter 
            //.Where(order => order.Order!.CreatedAt >= start && order.Order!.CreatedAt <= end
            //                                                && order.Product!.ProductId == productId);
        switch (timeRange)
        {
            case TimeRange.Daily:
            {
                var selectQuery = query
                    .GroupBy(order => new
                    {
                        date = order.Order!.CreatedAt.Date
                    })
                    .Select(group => new ProductAndTotalPerDate()
                    {
                        Total = group.Sum(order => order.Quantity * order.Price),
                        Date = group.Key.date,
                        TimeRange = TimeRange.Daily
                    });
                return await selectQuery.ToListAsync();
            }
            case TimeRange.Weekly:
            {
                var selectQuery = query.GroupBy(x => new
                    {
                        Year = x.Order!.CreatedAt.Year,
                        Week = (x.Order!.CreatedAt.DayOfYear - 1) / 7 + 1
                    })
                    .Select(group => new ProductAndTotalPerDate()
                    {
                        Total = group.Sum(order => order.Quantity * order.Price),
                        TimeRange = TimeRange.Weekly,
                        Week = group.Key.Week,
                        Year = group.Key.Year,
                    });
                return await selectQuery.ToListAsync();
            }
            case TimeRange.Monthly:
            {
                var selectQuery = query.GroupBy(x => new
                {
                    Year = x.Order!.CreatedAt.Year,
                    Month = x.Order!.CreatedAt.Month
                }).Select(group => new ProductAndTotalPerDate()
                {
                    Total = group.Sum(order => order.Quantity * order.Price),
                    TimeRange = TimeRange.Monthly,
                    Month = group.Key.Month,
                    Year = group.Key.Year,
                });
                return await selectQuery.ToListAsync();
            }
            case TimeRange.Quarterly:
            {
                var selectQuery = query.GroupBy(x => new
                {
                    Year = x.Order!.CreatedAt.Year,
                    Quarter = ((x.Order!.CreatedAt.Month - 1) / 3) + 1
                }).Select(group => new ProductAndTotalPerDate()
                {
                    Total = group.Sum(order => order.Quantity * order.Price),
                    TimeRange = TimeRange.Quarterly,
                    Quarter = group.Key.Quarter,
                    Year = group.Key.Year,
                });
                return await selectQuery.ToListAsync();
            }
            case TimeRange.Yearly:
            {
                var selectQuery = query.GroupBy(order => new
                {
                    Year = order.Order!.CreatedAt.Year
                }).Select(group => new ProductAndTotalPerDate()
                    {
                        Total = group.Sum(order => order.Quantity * order.Price),
                        TimeRange = TimeRange.Yearly,
                        Year = group.Key.Year,
                    });
                return await selectQuery.ToListAsync();
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(timeRange), timeRange, null);
        }
    }
}

using Backend.Models;
using Backend.Models.DTOMapping;
using Backend.Models.DTOs;
using DTO;
using Microsoft.EntityFrameworkCore;
using DeviceStatus = DTO.DeviceStatus;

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
                product => product.ProductIngredients!.All(pi => pi.Quantity > 0) 
                && product.ProductDevices!.All(d => d.Device!.DeviceStatus == Models.DeviceStatus.Active)),
            ProductStatusFilter.Unavailable => query.Where(
                product => product.ProductIngredients!.Any(pi => pi.Quantity <= 0)
                || product.ProductDevices!.Any(d => d.Device!.DeviceStatus == Models.DeviceStatus.Inactive)),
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
        var query = AppDbContext.Products.AsNoTracking();
        var productStatusFilter = (ProductStatusFilter)filter;
        query = productStatusFilter switch
        {
            ProductStatusFilter.Available => query.Where(
                product => product.ProductIngredients!.All(pi => pi.Quantity > 0) 
                           && product.ProductDevices!.All(d => d.Device!.DeviceStatus == Models.DeviceStatus.Active)),
            ProductStatusFilter.Unavailable => query.Where(
                product => product.ProductIngredients!.Any(pi => pi.Quantity <= 0)
                           || product.ProductDevices!.Any(d => d.Device!.DeviceStatus == Models.DeviceStatus.Inactive)),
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
        if (limit <= 0)
        {
            return await AppDbContext.OrderDetails
                .Include(od => od.Product)
                .Include(od => od.Order)
                .Where(order => order.Order!.CreatedAt >= start && order.Order!.CreatedAt <= end)
                .GroupBy(order => order.Product)
                .Select(group => new ProductAndCount()
                {
                    Name = group.Key!.Name,
                    Quantity = group.Sum(order => order.Quantity)
                })
                .OrderByDescending(pc => pc.Quantity)
                .ToListAsync();
        }
        
        return await AppDbContext.OrderDetails
            .Include(od => od.Product)
            .Include(od => od.Order)
            .Where(order => order.Order!.CreatedAt >= start && order.Order!.CreatedAt <= end)
            .GroupBy(order => order.Product)
            .Select(group => new ProductAndCount()
            {
                Name = group.Key!.Name,
                Quantity = group.Sum(order => order.Quantity)
            })
            .OrderByDescending(pc => pc.Quantity)
            .Skip(offset).Take(limit).ToListAsync();
    }
    
    
    public async Task<List<ProductAndProfit>> TotalByDateRangeAsync(DateTime start, DateTime end, int offset, int limit)
    {
        if (offset < 0)
            offset = 0;
        if (limit <= 0)
        {
            return await AppDbContext.OrderDetails
                .Include(od => od.Product)
                .Include(od => od.Order)
                .Where(order => order.Order!.CreatedAt >= start && order.Order!.CreatedAt <= end)
                .GroupBy(order => order.Product)
                .Select(group => new ProductAndProfit()
                {
                    Name = group.Key!.Name,
                    Profit = group.Sum(order => order.Quantity * order.Price)
                })
                .OrderByDescending(pc => pc.Profit)
                .ToListAsync();
        }
        
        return await AppDbContext.OrderDetails
            .Include(od => od.Product)
            .Include(od => od.Order)
            .Where(order => order.Order!.CreatedAt >= start && order.Order!.CreatedAt <= end)
            .GroupBy(order => order.Product)
            .Select(group => new ProductAndProfit()
            {
                Name = group.Key!.Name,
                Profit = group.Sum(order => order.Quantity * order.Price)
            })
            .OrderByDescending(pc => pc.Profit)
            .Skip(offset).Take(limit).ToListAsync();
    }
    
    public class ProductAndProfit
    {
        public string Name { get; set; } = "";
        public float Profit { get; set; } = 0;
    }
    
    public class ProductAndCount
    {
        public string Name { get; set; } = "";
        public int Quantity { get; set; } = 0;
    }
}

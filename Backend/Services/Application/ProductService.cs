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

    public async Task<List<ProductDTO>> GetAll(int offset, int limit)
    {
        if (offset < 0)
            offset = 0;
        if (limit <= 0)
            return await AppDbContext.Products
                .AsNoTracking()
                .OrderByDescending(product => product.UpdatedAt)
                .Include(p => p.ProductIngredients)
                .ThenInclude(pi => pi.Ingredient)
                .Include(p => p.ProductDevices)
                .ThenInclude(pd => pd.Device)
                .OrderByDescending(product => product.UpdatedAt)
                .Select(p => new ProductDTOMapper().ConvertTo(p))
                .ToListAsync();

        return await AppDbContext.Products
            .AsNoTracking()
            .OrderByDescending(product => product.UpdatedAt)
            .Include(p => p.ProductIngredients)
            .ThenInclude(pi => pi.Ingredient)
            .Include(p => p.ProductDevices)
            .ThenInclude(pd => pd.Device)
            .OrderByDescending(product => product.UpdatedAt)
            .Select(p => new ProductDTOMapper().ConvertTo(p))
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

    public Task<int> Count()
    {
        return AppDbContext.Products.CountAsync();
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
}

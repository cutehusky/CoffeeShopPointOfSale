using Backend.Models.DTOMapping;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services.Application;

public class ProductService : EntityFrameworkService, IRepository<ProductDTO>
{
    public ProductService(AppDbContext appDbContext) : base(appDbContext)
    {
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
                .Include(p => p.ProductIngredients)
                .ThenInclude(pi => pi.Ingredient)
                .Include(p => p.ProductDevices)
                .ThenInclude(pd => pd.Device)
                .Select(p => new ProductDTOMapper().ConvertTo(p))
                .ToListAsync();

        return await AppDbContext.Products
            .AsNoTracking()
            .Include(p => p.ProductIngredients)
            .ThenInclude(pi => pi.Ingredient)
            .Include(p => p.ProductDevices)
            .ThenInclude(pd => pd.Device)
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
}

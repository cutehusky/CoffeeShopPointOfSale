using DTO;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services.Application;

public class ProductService: EntityFrameworkService, IRepository<ProductDTO>
{
    public ProductService(AppDbContext appDbContext) : base(appDbContext)
    {
    }

    public Task<bool> Add(ProductDTO value)
    {
        throw new NotImplementedException();
    }

    public Task<List<ProductDTO>> GetAll(int offset, int limit)
    {
        throw new NotImplementedException();
    }

    public Task<ProductDTO?> GetById(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> Update(ProductDTO newValue)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteById(Guid id)
    {
        throw new NotImplementedException();
    }
}
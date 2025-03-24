using DTO;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services.Application;

public class SalesPromotionService: EntityFrameworkService, IRepository<SalesPromotionDTO>
{
    public SalesPromotionService(AppDbContext appDbContext) : base(appDbContext)
    {
    }

    public Task<bool> Add(SalesPromotionDTO value)
    {
        throw new NotImplementedException();
    }

    public Task<List<SalesPromotionDTO>> GetAll(int offset, int limit)
    {
        throw new NotImplementedException();
    }

    public Task<SalesPromotionDTO?> GetById(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> Update(SalesPromotionDTO newValue)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteById(Guid id)
    {
        throw new NotImplementedException();
    }
}
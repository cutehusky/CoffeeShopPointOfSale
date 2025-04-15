using Backend.Models;
using Backend.Models.DTOMapping;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services.Application;

public class SalesPromotionService: EntityFrameworkService, IRepository<SalesPromotionDTO>
{
    public SalesPromotionService(AppDbContext appDbContext) : base(appDbContext)
    {
    }

    public async Task<bool> Add(SalesPromotionDTO value)
    {
        try
        {
            await AppDbContext.SalesPromotions.AddAsync(
                new SalesPromotionDTOMapper().ConvertFrom(value));
            var rowAffected = await AppDbContext.SaveChangesAsync();
            return rowAffected != 0;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return false;
        }
    }

    public async Task<List<SalesPromotionDTO>> GetAll(int offset, int limit, int filter)
    {
        if (offset < 0)
            offset = 0;
        var now = DateTime.Now.ToUniversalTime();
        IQueryable<SalesPromotion> query = AppDbContext.SalesPromotions.AsNoTracking()
            .Include(promotion => promotion.ProductRequired)
            .ThenInclude(product => product.Product);
        var salesPromotionStatusFilter = (PromotionStatusFilter)filter;
        query = salesPromotionStatusFilter switch
        {
            PromotionStatusFilter.Active => query.Where(salesPromotion => salesPromotion.StartDate <= now 
                                                                          && salesPromotion.ValidUntil >= now),
            PromotionStatusFilter.Expired => query.Where(salesPromotion => salesPromotion.ValidUntil < now),
            PromotionStatusFilter.NotStarted => query.Where(salesPromotion => salesPromotion.StartDate > now),
            _ => query
        };
        var selectQuery = query
            .OrderByDescending(salesPromotion => salesPromotion.UpdatedAt)
            .Select(salesPromotion => new SalesPromotionDTOMapper().ConvertTo(salesPromotion));
        if (limit <= 0)
            return await selectQuery.ToListAsync();
        return await selectQuery
            .Skip(offset)
            .Take(limit)
            .ToListAsync();
    }

    public async Task<SalesPromotionDTO?> GetById(Guid id)
    {
        return await AppDbContext.SalesPromotions
            .Where(salesPromotion => salesPromotion.PromoId == id)
            .Include((promotion => promotion.ProductRequired))
            .ThenInclude(product => product.Product)
            .Select(salesPromotion =>
            new SalesPromotionDTOMapper().ConvertTo(salesPromotion)).AsNoTracking().FirstOrDefaultAsync();
    }

    public async Task<bool> Update(SalesPromotionDTO newValue)
    {
        var target = await AppDbContext.SalesPromotions
            .Where(salesPromotion => newValue.PromoId == salesPromotion.PromoId)
            .Include(promotion => promotion.ProductRequired)
            .FirstOrDefaultAsync();
        if (target == null)
        {
            return false;
        }

        new SalesPromotionDTOMapper().CopyFrom(target, newValue);
        var rowAffect = await AppDbContext.SaveChangesAsync();
        return rowAffect != 0;
    }

    public async Task<bool> DeleteById(Guid id)
    {
        var rowAffected = await AppDbContext.SalesPromotions
            .Where(v => v.PromoId == id)
            .ExecuteDeleteAsync();
        return rowAffected != 0;
    }

    public Task<int> Count(int filter)
    {
        var query = AppDbContext.SalesPromotions.AsNoTracking();
        var salesPromotionStatusFilter = (PromotionStatusFilter)filter;
        var now = DateTime.Now.ToUniversalTime();
        query = salesPromotionStatusFilter switch
        {
            PromotionStatusFilter.Active => query.Where(salesPromotion => salesPromotion.StartDate <= now 
                                                                          && salesPromotion.ValidUntil >= now),
            PromotionStatusFilter.Expired => query.Where(salesPromotion => salesPromotion.ValidUntil < now),
            PromotionStatusFilter.NotStarted => query.Where(salesPromotion => salesPromotion.StartDate > now),
            _ => query
        };
        return query.CountAsync();
    }
}
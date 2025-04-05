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

    public async Task<List<SalesPromotionDTO>> GetAll(int offset, int limit)
    {
        if (offset < 0)
            offset = 0;
        if (limit <= 0)
            return await AppDbContext.SalesPromotions
                .Include(promotion => promotion.ProductRequired)
                .ThenInclude(product => product.Product)
                .OrderByDescending(sp=> sp.UpdatedAt)
                .AsNoTracking()
                .Select(salesPromotion =>
                new SalesPromotionDTOMapper().ConvertTo(salesPromotion)).ToListAsync();
        return await AppDbContext.SalesPromotions
            .Include(promotion => promotion.ProductRequired)
            .ThenInclude(product => product.Product)
            .OrderByDescending(sp => sp.UpdatedAt)
            .AsNoTracking()
            .Select(salesPromotion =>
            new SalesPromotionDTOMapper().ConvertTo(salesPromotion))
            .Skip(offset).Take(limit).ToListAsync();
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

    public Task<int> Count()
    {
        return AppDbContext.SalesPromotions.CountAsync();
    }
}
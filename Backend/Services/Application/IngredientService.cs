using DTO;
using Backend.Models.DTOMapping;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services.Application;

public class IngredientService: EntityFrameworkService, IRepository<IngredientDTO>
{
    public IngredientService(AppDbContext appDbContext) : base(appDbContext)
    {
    }

    public async Task<bool> Add(IngredientDTO value)
    {
        try
        {
            var ingredient = new IngredientDTOMapper().ConvertFrom(value);
            await AppDbContext.Ingredients.AddAsync(ingredient);

            var rowAffected = await AppDbContext.SaveChangesAsync();
            return rowAffected != 0;

        }
        catch (Exception ex)
        {
            return false;
        }
    }

    public async Task<List<IngredientDTO>> GetAll(int offset, int limit, int filter)
    {
        if (offset < 0)
            offset = 0;
        var query = AppDbContext.Ingredients.AsNoTracking();
        var ingredientStatusFilter = (IngredientStatusFilter)filter;
        query = ingredientStatusFilter switch
        {
            IngredientStatusFilter.Normal => query.Where(ingredient =>
                ingredient.Quantity > 0 && ingredient.Quantity > ingredient.WarningThreshold),
            IngredientStatusFilter.Warning => query.Where(ingredient =>
                ingredient.Quantity > 0 && ingredient.Quantity <= ingredient.WarningThreshold),
            IngredientStatusFilter.OutOfStock => query.Where(ingredient => ingredient.Quantity <= 0),
            _ => query
        };
        
        var selectQuery = query
            .OrderByDescending(ingredient => ingredient.UpdatedAt)
            .Select(ingredient => new IngredientDTOMapper().ConvertTo(ingredient));

        if (limit <= 0)
            return await selectQuery.ToListAsync();
        return await selectQuery.Skip(offset)
                .Take(limit)
                .ToListAsync();
    }

    public async Task<IngredientDTO?> GetById(Guid id)
    {
        return await AppDbContext.Ingredients
                .Where(ingredient => ingredient.IngredientId == id)
                .Select(ingredient => new IngredientDTOMapper()
                .ConvertTo(ingredient))
                .AsNoTracking()
                .FirstOrDefaultAsync();
    }

    public async Task<bool> Update(IngredientDTO newValue)
    {
        var target = await AppDbContext.Ingredients
            .Where(ingredient => newValue.IngredientId == ingredient.IngredientId)
            .FirstOrDefaultAsync();
        if (target == null)
        {
            return false;
        }

        new IngredientDTOMapper().CopyFrom(target, newValue);
        var rowAffected = await AppDbContext.SaveChangesAsync();
        return rowAffected != 0;
    }

    public async Task<bool> DeleteById(Guid id)
    {
        var rowAffected = await AppDbContext.Ingredients
                            .Where(ingredient => ingredient.IngredientId == id)
                            .ExecuteDeleteAsync();
        return rowAffected != 0;
    }

    public Task<int> Count(int filter)
    {
        var query = AppDbContext.Ingredients.AsNoTracking();
        var ingredientStatusFilter = (IngredientStatusFilter)filter;
        query = ingredientStatusFilter switch
        {
            IngredientStatusFilter.Normal => query.Where(ingredient =>
                ingredient.Quantity > 0 && ingredient.Quantity > ingredient.WarningThreshold),
            IngredientStatusFilter.Warning => query.Where(ingredient =>
                ingredient.Quantity > 0 && ingredient.Quantity <= ingredient.WarningThreshold),
            IngredientStatusFilter.OutOfStock => query.Where(ingredient => ingredient.Quantity <= 0),
            _ => query
        };
        return query.CountAsync();
    }
}
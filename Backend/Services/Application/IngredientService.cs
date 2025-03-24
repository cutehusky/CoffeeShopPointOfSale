using DTO;
using Microsoft.EntityFrameworkCore;

namespace Backend.Services.Application;

public class IngredientService: EntityFrameworkService, IRepository<IngredientDTO>
{
    public IngredientService(AppDbContext appDbContext) : base(appDbContext)
    {
    }

    public Task<bool> Add(IngredientDTO value)
    {
        throw new NotImplementedException();
    }

    public Task<List<IngredientDTO>> GetAll(int offset, int limit)
    {
        throw new NotImplementedException();
    }

    public Task<IngredientDTO?> GetById(Guid id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> Update(IngredientDTO newValue)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteById(Guid id)
    {
        throw new NotImplementedException();
    }
}
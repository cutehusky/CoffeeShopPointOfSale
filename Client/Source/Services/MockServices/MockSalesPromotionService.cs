using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.MockServices;

public class MockSalesPromotionService: ISalesPromotionService
{
    public Task<bool> Add(SalesPromotionDTO value)
    {
        throw new NotImplementedException();
    }

    public Task<Tuple<List<SalesPromotionDTO>, int>> GetAll(int offset, int limit, int filter)
    {
        throw new System.NotImplementedException();
    }

    public Task<SalesPromotionDTO?> GetById(Guid id)
    {
        throw new System.NotImplementedException();
    }

    public Task<bool> Update(SalesPromotionDTO newValue)
    {
        throw new System.NotImplementedException();
    }

    public Task<bool> DeleteById(Guid id)
    {
        throw new System.NotImplementedException();
    }
}
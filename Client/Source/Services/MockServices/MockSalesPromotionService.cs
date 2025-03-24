using System.Collections.Generic;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.MockServices;

public class MockSalesPromotionService: ISalesPromotionService
{
    public List<SalesPromotionDTO> GetAll(int offset, int limit)
    {
        throw new System.NotImplementedException();
    }

    public SalesPromotionDTO? GetById(string id)
    {
        throw new System.NotImplementedException();
    }

    public void Update(SalesPromotionDTO newValue)
    {
        throw new System.NotImplementedException();
    }

    public void DeleteById(string id)
    {
        throw new System.NotImplementedException();
    }
}
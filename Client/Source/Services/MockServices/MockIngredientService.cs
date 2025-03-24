using System.Collections.Generic;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.MockServices;

public class MockIngredientService: IIngredientService
{
    public List<IngredientDTO> GetAll(int offset, int limit)
    {
        throw new System.NotImplementedException();
    }

    public IngredientDTO? GetById(string id)
    {
        throw new System.NotImplementedException();
    }

    public void Update(IngredientDTO newValue)
    {
        throw new System.NotImplementedException();
    }

    public void DeleteById(string id)
    {
        throw new System.NotImplementedException();
    }
}
using System.Collections.Generic;
using System.Net.Http;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.RestServices;

public class RestIngredientService: RestService, IIngredientService
{
    public RestIngredientService(HttpClient httpClient) : base(httpClient)
    {
    }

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
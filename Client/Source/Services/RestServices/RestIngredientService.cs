using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.RestServices;

public class RestIngredientService: RestService, IIngredientService
{
    public RestIngredientService(HttpClient httpClient) : base(httpClient)
    {
    }

    public Task<bool> Add(IngredientDTO value)
    {
        throw new NotImplementedException();
    }

    public Task<List<IngredientDTO>> GetAll(int offset, int limit)
    {
        throw new System.NotImplementedException();
    }

    public Task<IngredientDTO?> GetById(Guid id)
    {
        throw new System.NotImplementedException();
    }

    public Task<bool> Update(IngredientDTO newValue)
    {
        throw new System.NotImplementedException();
    }

    public Task<bool> DeleteById(Guid id)
    {
        throw new System.NotImplementedException();
    }
}
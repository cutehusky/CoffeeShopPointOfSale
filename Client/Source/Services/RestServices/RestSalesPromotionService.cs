using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.RestServices;

public class RestSalesPromotionService: RestService, ISalesPromotionService
{
    public RestSalesPromotionService(HttpClient httpClient) : base(httpClient)
    {
    }

    public Task<bool> Add(SalesPromotionDTO value)
    {
        throw new NotImplementedException();
    }

    public Task<List<SalesPromotionDTO>> GetAll(int offset, int limit)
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
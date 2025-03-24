using System.Collections.Generic;
using System.Net.Http;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.RestServices;

public class RestSalesPromotionService: RestService, ISalesPromotionService
{
    public RestSalesPromotionService(HttpClient httpClient) : base(httpClient)
    {
    }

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
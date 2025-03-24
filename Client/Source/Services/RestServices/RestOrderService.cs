using System.Collections.Generic;
using System.Net.Http;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.RestServices;

public class RestOrderService: RestService, IOrderService
{
    public RestOrderService(HttpClient httpClient) : base(httpClient)
    {
    }

    public List<OrderDTO> GetAll(int offset, int limit)
    {
        throw new System.NotImplementedException();
    }

    public OrderDTO? GetById(string id)
    {
        throw new System.NotImplementedException();
    }

    public void Update(OrderDTO newValue)
    {
        throw new System.NotImplementedException();
    }

    public void DeleteById(string id)
    {
        throw new System.NotImplementedException();
    }
}
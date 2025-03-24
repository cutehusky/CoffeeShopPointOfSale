using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.RestServices;

public class RestOrderService: RestService, IOrderService
{
    public RestOrderService(HttpClient httpClient) : base(httpClient)
    {
    }

    public Task<bool> Add(OrderDTO value)
    {
        throw new NotImplementedException();
    }

    public Task<List<OrderDTO>> GetAll(int offset, int limit)
    {
        throw new System.NotImplementedException();
    }

    public Task<OrderDTO?> GetById(Guid id)
    {
        throw new System.NotImplementedException();
    }

    public Task<bool> Update(OrderDTO newValue)
    {
        throw new System.NotImplementedException();
    }

    public Task<bool> DeleteById(Guid id)
    {
        throw new System.NotImplementedException();
    }
}
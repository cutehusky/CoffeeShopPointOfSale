using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.RestServices;

public class RestProductService: RestService, IProductService
{
    public RestProductService(HttpClient httpClient) : base(httpClient)
    {
    }

    public Task<bool> Add(ProductDTO value)
    {
        throw new NotImplementedException();
    }

    public Task<List<ProductDTO>> GetAll(int offset, int limit)
    {
        throw new System.NotImplementedException();
    }

    public Task<ProductDTO?> GetById(Guid id)
    {
        throw new System.NotImplementedException();
    }

    public Task<bool> Update(ProductDTO newValue)
    {
        throw new System.NotImplementedException();
    }

    public Task<bool> DeleteById(Guid id)
    {
        throw new System.NotImplementedException();
    }
}
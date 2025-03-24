using System.Collections.Generic;
using System.Net.Http;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.RestServices;

public class RestProductService: RestService, IProductService
{
    public RestProductService(HttpClient httpClient) : base(httpClient)
    {
    }

    public List<ProductDTO> GetAll(int offset, int limit)
    {
        throw new System.NotImplementedException();
    }

    public ProductDTO? GetById(string id)
    {
        throw new System.NotImplementedException();
    }

    public void Update(ProductDTO newValue)
    {
        throw new System.NotImplementedException();
    }

    public void DeleteById(string id)
    {
        throw new System.NotImplementedException();
    }
}
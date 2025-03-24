using System.Collections.Generic;
using System.Net.Http;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.RestServices;

public class RestVoucherService: RestService, IVoucherService
{
    public RestVoucherService(HttpClient httpClient) : base(httpClient)
    {
    }
    
    public List<VoucherDTO> GetAll(int offset, int limit)
    {
        throw new System.NotImplementedException();
    }

    public VoucherDTO? GetById(string id)
    {
        throw new System.NotImplementedException();
    }

    public void Update(VoucherDTO newValue)
    {
        throw new System.NotImplementedException();
    }

    public void DeleteById(string id)
    {
        throw new System.NotImplementedException();
    }
}
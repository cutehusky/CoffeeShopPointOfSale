using System.Collections.Generic;
using System.Net.Http;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.RestServices;

public class RestDeviceService: RestService, IDeviceService
{
    public RestDeviceService(HttpClient httpClient) : base(httpClient)
    {
    }

    public List<DeviceDTO> GetAll(int offset, int limit)
    {
        throw new System.NotImplementedException();
    }

    public DeviceDTO? GetById(string id)
    {
        throw new System.NotImplementedException();
    }

    public void Update(DeviceDTO newValue)
    {
        throw new System.NotImplementedException();
    }

    public void DeleteById(string id)
    {
        throw new System.NotImplementedException();
    }
}
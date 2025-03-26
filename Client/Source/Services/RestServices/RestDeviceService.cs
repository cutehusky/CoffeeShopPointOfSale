using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.RestServices;

public class RestDeviceService: RestService, IDeviceService
{
    public RestDeviceService(HttpClient httpClient) : base(httpClient)
    {
    }

    public async Task<bool> Add(DeviceDTO value)
    {
        var response = await HttpClient.PostAsJsonAsync("api/Device/Add", value);
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<ActionResponse<bool>>();
            return result is { Result: true };
        }
        // Debug.WriteLine(response.StatusCode);
        return false;
    }

    public async Task<List<DeviceDTO>> GetAll(int offset, int limit)
    {
        var response = await HttpClient.GetAsync($"api/Device/GetAll?limit={limit}&offset={offset}");
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<List<DeviceDTO>>();
            return result ?? new List<DeviceDTO>();
        }
        // Debug.WriteLine(response.StatusCode);
        return [];
    }

    public async Task<DeviceDTO?> GetById(Guid id)
    {
        var response = await HttpClient.GetAsync($"api/Device/GetById?id={id}");
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<DeviceDTO>();
            return result;
        }
        // Debug.WriteLine(response.StatusCode);
        return null;
    }

    public async Task<bool> Update(DeviceDTO newValue)
    {
        var response = await HttpClient.PostAsJsonAsync("api/Device/Update", newValue);
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<ActionResponse<bool>>();
            return result is { Result: true };
        }
        // Debug.WriteLine(response.StatusCode);
        return false;
    }

    public async Task<bool> DeleteById(Guid id)
    {
        var response = await HttpClient.PostAsJsonAsync($"api/Device/DeleteById", new IdRequest() {Id = id.ToString()});
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<ActionResponse<bool>>();
            return result is { Result: true };
        }
        // Debug.WriteLine(response.StatusCode);
        return false;
    }
}
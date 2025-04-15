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

    public async Task<Tuple<List<DeviceDTO>, int>> GetAll(int offset, int limit, int filter)
    {
        var response = await HttpClient.GetAsync($"api/Device/GetAll?limit={limit}&offset={offset}&filter={filter}");
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<GetAllResponse<DeviceDTO>>();
            return new Tuple<List<DeviceDTO>, int>(result?.Result ?? [], result?.Total ?? 0);
        }
        // Debug.WriteLine(response.StatusCode);
        return new Tuple<List<DeviceDTO>, int>([], 0);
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
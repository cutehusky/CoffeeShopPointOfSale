using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.RestServices;

public class RestSalesPromotionService: RestService, ISalesPromotionService
{
    public RestSalesPromotionService(HttpClient httpClient) : base(httpClient)
    {
    }

    public async Task<bool> Add(SalesPromotionDTO value)
    {
        var response = await HttpClient.PostAsJsonAsync("api/SalesPromotion/Add", value);
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<ActionResponse<bool>>();
            return result is { Result: true };
        }
        Debug.WriteLine(response.StatusCode);
        return false;
    }

    public async Task<Tuple<List<SalesPromotionDTO>, int>> GetAll(int offset, int limit, int filter)
    {
        var response = await HttpClient.GetAsync($"api/SalesPromotion/GetAll?limit={limit}&offset={offset}&filter={filter}");
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<GetAllResponse<SalesPromotionDTO>>();
            return new Tuple<List<SalesPromotionDTO>, int>(result?.Result ?? [], result?.Total ?? 0);
        }
        Debug.WriteLine(response.StatusCode);
        return new Tuple<List<SalesPromotionDTO>, int>([], 0);
    }

    public async Task<SalesPromotionDTO?> GetById(Guid id)
    {
        var response = await HttpClient.GetAsync($"api/SalesPromotion/GetById?id={id}");
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<SalesPromotionDTO>();
            return result;
        }
        Debug.WriteLine(response.StatusCode);
        return null;
    }

    public async Task<bool> Update(SalesPromotionDTO newValue)
    {
        var response = await HttpClient.PostAsJsonAsync("api/SalesPromotion/Update", newValue);
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<ActionResponse<bool>>();
            return result is { Result: true };
        }
        Debug.WriteLine(response.StatusCode);
        return false;
    }

    public async Task<bool> DeleteById(Guid id)
    {
        var response = await HttpClient.PostAsJsonAsync($"api/SalesPromotion/DeleteById", new IdRequest() {Id = id.ToString()});
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<ActionResponse<bool>>();
            return result is { Result: true };
        }
        Debug.WriteLine(response.StatusCode);
        return false;
    }
}
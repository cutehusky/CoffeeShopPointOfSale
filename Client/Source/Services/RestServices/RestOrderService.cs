using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.RestServices;

public class RestOrderService : RestService, IOrderService
{
    public RestOrderService(HttpClient httpClient) : base(httpClient)
    {
    }

    public async Task<bool> Add(OrderDTO value)
    {
        var response = await HttpClient.PostAsJsonAsync("api/Order/Add", value);
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<ActionResponse<bool>>();
            return result is { Result: true };
        }
        return false;
    }

    public async Task<Tuple<List<OrderDTO>, int>> GetAll(int offset, int limit, int filter)
    {
        var response = await HttpClient.GetAsync($"api/Order/GetAll?limit={limit}&offset={offset}&filter={filter}");
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<GetAllResponse<OrderDTO>>();
            return new Tuple<List<OrderDTO>, int>(result?.Result ?? [], result?.Total ?? 0);
        }
        return new Tuple<List<OrderDTO>, int>([], 0);
    }

    public async Task<OrderDTO?> GetById(Guid id)
    {
        var response = await HttpClient.GetAsync($"api/Order/GetById?id={id}");
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<OrderDTO>();
            return result;
        }
        return null;
    }

    public async Task<Tuple<List<OrderDTO>, int>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var startDateStr = Uri.EscapeDataString(startDate.ToString("yyyy-MM-dd"));
        var endDateStr = Uri.EscapeDataString(endDate.ToString("yyyy-MM-dd"));

        var response = await HttpClient.GetAsync($"api/Order/by-date-range?startDate={startDateStr}&endDate={endDateStr}");
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<GetAllResponse<OrderDTO>>();
            return new Tuple<List<OrderDTO>, int>(result?.Result ?? [], result?.Total ?? 0);
        }
        return new Tuple<List<OrderDTO>, int>([], 0);
    }

    public async Task<bool> Update(OrderDTO newValue)
    {
        var response = await HttpClient.PostAsJsonAsync("api/Order/Update", newValue);
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<ActionResponse<bool>>();
            return result is { Result: true };
        }
        return false;
    }

    public async Task<bool> DeleteById(Guid id)
    {
        var response = await HttpClient.PostAsJsonAsync("api/Order/DeleteById", new IdRequest { Id = id.ToString() });
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<ActionResponse<bool>>();
            return result is { Result: true };
        }
        return false;
    }
}

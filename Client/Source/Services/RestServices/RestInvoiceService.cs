using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.RestServices;

public class RestInvoiceService: RestService, IInvoiceService
{
    public RestInvoiceService(HttpClient httpClient) : base(httpClient)
    {
    }

    public async Task<bool> Add(InvoiceDTO value)
    {
        var response = await HttpClient.PostAsJsonAsync("api/Invoice/Add", value);
        if (response.StatusCode == HttpStatusCode.OK) 
        {
            var result = await response.Content.ReadFromJsonAsync<ActionResponse<bool>>();
            return result is {  Result: true };
        }
        return false;
    }

    public async Task<Tuple<List<InvoiceDTO>, int>> GetAll(int offset, int limit, int filter)
    {
        var response = await HttpClient.GetAsync($"api/Invoice/GetAll?limit={limit}&offset={offset}");
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<GetAllResponse<InvoiceDTO>>();
            return new Tuple<List<InvoiceDTO>, int>(result?.Result ?? [], result?.Total ?? 0);
        }
        return new Tuple<List<InvoiceDTO>, int>([], 0);
    }

    public async Task<InvoiceDTO?> GetById(Guid id)
    {
        var response = await HttpClient.GetAsync($"api/Invoice/GetById?id={id}");
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<InvoiceDTO>();
            return result;
        }
        // Debug.WriteLine(response.StatusCode);
        return null;
    }

    public async Task<bool> Update(InvoiceDTO newValue)
    {
        var response = await HttpClient.PostAsJsonAsync("api/Invoice/Update", newValue);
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
        var response = await HttpClient.PostAsJsonAsync($"api/Invoice/DeleteById", new IdRequest() { Id = id.ToString() });
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<ActionResponse<bool>>();
            return result is { Result: true };
        }
        // Debug.WriteLine(response.StatusCode);
        return false;
    }

    public async Task<Tuple<List<InvoiceDTO>, int>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        var response = await HttpClient.GetAsync($"api/Invoice/by-date-range?startDate={startDate}&endDate={endDate}");
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<GetAllResponse<InvoiceDTO>>();
            return new Tuple<List<InvoiceDTO>, int>(result?.Result ?? [], result?.Total ?? 0);
        }
        return new Tuple<List<InvoiceDTO>, int>([], 0);
    }
}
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

    public async Task<List<InvoiceDTO>> GetAll(int offset, int limit)
    {
        var response = await HttpClient.GetAsync($"api/Invoice/GetAll?limit={limit}&offset={offset}");
        if (response.StatusCode == HttpStatusCode.OK) { 
            var result = await response.Content.ReadFromJsonAsync<List<InvoiceDTO>>();
            return result ?? new List<InvoiceDTO>();
        }
        return [];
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
}
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.RestServices;

public class RestVoucherService : RestService, IVoucherService
{
    public RestVoucherService(HttpClient httpClient) : base(httpClient)
    {
    }

    public async Task<bool> Add(VoucherDTO value)
    {
        var response = await HttpClient.PostAsJsonAsync("api/Voucher/Add", value);
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<ActionResponse<bool>>();
            return result is { Result: true };
        }
        // Debug.WriteLine(response.StatusCode);
        return false;
    }

    public async Task<Tuple<List<VoucherDTO>, int>> GetAll(int offset, int limit, int filter)
    {
        var response = await HttpClient.GetAsync($"api/Voucher/GetAll?limit={limit}&offset={offset}&filter={filter}");
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<GetAllResponse<VoucherDTO>>();
            return new Tuple<List<VoucherDTO>, int>(result?.Result ?? [], result?.Total ?? 0);
        }
        // Debug.WriteLine(response.StatusCode);
        return new Tuple<List<VoucherDTO>, int>([], 0);
    }

    public async Task<VoucherDTO?> GetById(Guid id)
    {
        var response = await HttpClient.GetAsync($"api/Voucher/GetById?id={id}");
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<VoucherDTO>();
            return result;
        }
        // Debug.WriteLine(response.StatusCode);
        return null;
    }

    public async Task<VoucherDTO?> GetByCode(string code)
    {
        var response = await HttpClient.GetAsync($"api/Voucher/GetByCode?code={code}");
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<VoucherDTO>();
            return result;
        }
        // Debug.WriteLine(response.StatusCode);
        return null;
    }

    public async Task<bool> Update(VoucherDTO newValue)
    {
        var response = await HttpClient.PostAsJsonAsync("api/Voucher/Update", newValue);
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
        var response = await HttpClient.PostAsJsonAsync($"api/Voucher/DeleteById", new IdRequest() { Id = id.ToString() });
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<ActionResponse<bool>>();
            return result is { Result: true };
        }
        // Debug.WriteLine(response.StatusCode);
        return false;
    }
}
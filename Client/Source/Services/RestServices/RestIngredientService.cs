using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.RestServices;

public class RestIngredientService: RestService, IIngredientService
{
    public RestIngredientService(HttpClient httpClient) : base(httpClient)
    {
    }

    public async Task<bool> Add(IngredientDTO value)
    {
        var response = await HttpClient.PostAsJsonAsync("api/Ingredient/Add", value);
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<ActionResponse<bool>>();
            return result is { Result: true };
        }
        // Debug.WriteLine(response.StatusCode);
        return false;
    }

    public async Task<Tuple<List<IngredientDTO>, int>> GetAll(int offset, int limit, int filter)
    {
        var response = await HttpClient.GetAsync($"api/Ingredient/GetAll?limit={limit}&offset={offset}&filter={filter}");
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<GetAllResponse<IngredientDTO>>();
            return new Tuple<List<IngredientDTO>, int>(result?.Result ?? [], result?.Total ?? 0);
        }
        // Debug.WriteLine(response.StatusCode);
        return new Tuple<List<IngredientDTO>, int>([], 0);
    }

    public async Task<IngredientDTO?> GetById(Guid id)
    {
        var response = await HttpClient.GetAsync($"api/Ingredient/GetById?id={id}");
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<IngredientDTO>();
            return result;
        }
        // Debug.WriteLine(response.StatusCode);
        return null;
    }

    public async Task<bool> Update(IngredientDTO newValue)
    {
        var response = await HttpClient.PostAsJsonAsync("api/Ingredient/Update", newValue);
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
        var response = await HttpClient.PostAsJsonAsync($"api/Ingredient/DeleteById", new IdRequest() { Id = id.ToString() });
        if (response.StatusCode == HttpStatusCode.OK)
        {
            var result = await response.Content.ReadFromJsonAsync<ActionResponse<bool>>();
            return result is { Result: true };
        }
        // Debug.WriteLine(response.StatusCode);
        return false;
    }
}
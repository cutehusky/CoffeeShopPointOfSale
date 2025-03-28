using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.RestServices
{
    public class RestProductService : RestService, IProductService
    {
        public RestProductService(HttpClient httpClient) : base(httpClient)
        {
        }

        public async Task<bool> Add(ProductDTO value)
        {
            var response = await HttpClient.PostAsJsonAsync("api/Product/Add", value);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var result = await response.Content.ReadFromJsonAsync<ActionResponse<bool>>();
                return result is { Result: true };
            }
            return false;
        }

        public async Task<List<ProductDTO>> GetAll(int offset, int limit)
        {
            var response = await HttpClient.GetAsync($"api/Product/GetAll?limit={limit}&offset={offset}");
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var result = await response.Content.ReadFromJsonAsync<List<ProductDTO>>();
                return result ?? new List<ProductDTO>();
            }
            return [];
        }

        public async Task<ProductDTO?> GetById(Guid id)
        {
            var response = await HttpClient.GetAsync($"api/Product/GetById?id={id}");
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var result = await response.Content.ReadFromJsonAsync<ProductDTO>();
                return result;
            }
            return null;
        }

        public async Task<bool> Update(ProductDTO newValue)
        {
            var response = await HttpClient.PostAsJsonAsync("api/Product/Update", newValue);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var result = await response.Content.ReadFromJsonAsync<ActionResponse<bool>>();
                return result is { Result: true };
            }
            return false;
        }

        public async Task<bool> DeleteById(Guid id)
        {
            var response = await HttpClient.PostAsJsonAsync("api/Product/DeleteById", new IdRequest { Id = id.ToString() });
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var result = await response.Content.ReadFromJsonAsync<ActionResponse<bool>>();
                return result is { Result: true };
            }
            return false;
        }
    }
}

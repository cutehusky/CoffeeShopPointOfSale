using DTO;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.Services.Interfaces;

namespace CoffeeShopPointOfSale.Services.RestServices
{
    public class RestLLMService : RestService, ILLMService
    {
        public RestLLMService(HttpClient httpClient) : base(httpClient)
        {
        }

        public async Task<List<ChartDataFloat>> GetLLMSearchChart(string prompt)
        {
            var response = await HttpClient.PostAsJsonAsync("api/llmSearch/buildChart", new { Prompt = prompt });
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<List<ChartDataFloat>>();
                return result ?? new List<ChartDataFloat>();
            }
            return new List<ChartDataFloat>();
        }

        public async Task<List<DeviceDTO>> GetLLMSearchDevice(string prompt)
        {
            var response = await HttpClient.PostAsJsonAsync("api/llmSearch/searchDevice", new { Prompt = prompt });
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<List<DeviceDTO>>();
                return result ?? new List<DeviceDTO>();
            }
            return new List<DeviceDTO>();
        }

        public async Task<List<IngredientDTO>> GetLLMSearchIngredient(string prompt)
        {
            var response = await HttpClient.PostAsJsonAsync("api/llmSearch/searchIngredient", new { Prompt = prompt });
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<List<IngredientDTO>>();
                return result ?? new List<IngredientDTO>();
            }
            return new List<IngredientDTO>();
        }

        public async Task<List<InvoiceDTO>> GetLLMSearchInvoice(string prompt)
        {
            var response = await HttpClient.PostAsJsonAsync("api/llmSearch/searchInvoice", new { Prompt = prompt });
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<List<InvoiceDTO>>();
                return result ?? new List<InvoiceDTO>();
            }
            return new List<InvoiceDTO>();
        }

        public async Task<List<OrderDTO>> GetLLMSearchOrder(string prompt)
        {
            var response = await HttpClient.PostAsJsonAsync("api/llmSearch/searchOrder", new { Prompt = prompt });
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<List<OrderDTO>>();
                return result ?? new List<OrderDTO>();
            }
            return new List<OrderDTO>();
        }

        public async Task<List<ProductDTO>> GetLLMSearchProduct(string prompt)
        {
            var response = await HttpClient.PostAsJsonAsync("api/llmSearch/searchProduct", new { Prompt = prompt });
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<List<ProductDTO>>();
                return result ?? new List<ProductDTO>();
            }
            return new List<ProductDTO>();
        }
    }
}

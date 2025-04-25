using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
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

        public async Task<Tuple<List<ProductDTO>, int>> GetAll(int offset, int limit, int filter)
        {
            var response = await HttpClient.GetAsync($"api/Product/GetAll?limit={limit}&offset={offset}&filter={filter}");
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var result = await response.Content.ReadFromJsonAsync<GetAllResponse<ProductDTO>>();
                return new Tuple<List<ProductDTO>, int>(result?.Result ?? [], result?.Total ?? 0);
            }
            return new Tuple<List<ProductDTO>, int>([], 0);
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

        public async Task<bool> UploadFileAsync(Guid id, string path, string fileName, Stream stream)
        {
            var multipartContent = new MultipartFormDataContent();
            multipartContent.Add(GetStreamContent(stream), "File", fileName);
            multipartContent.Add(new StringContent(id.ToString()), "Id");
            multipartContent.Add(new StringContent(path), "Path");
            var response = await HttpClient.PostAsync("api/Product/AddImage", multipartContent);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var result = await response.Content.ReadFromJsonAsync<ActionResponse<bool>>();
                return result is { Result: true };
            }
            return false;
        }

        public Task<bool> DeleteFileAsync(string fileName)
        {
            throw new NotImplementedException();
        }

        public async Task<Stream?> GetFileAsync(string filePath)
        {
            var response = await HttpClient.GetAsync($"api/Product/GetImage?filePath={Uri.EscapeDataString(filePath)}");
            if (response.StatusCode == HttpStatusCode.OK)
            {
                await using var result = await response.Content.ReadAsStreamAsync();
                var res = new MemoryStream();
                await result.CopyToAsync(res);
                res.Position = 0;
                return res;
            }
            return null;
        }

        public Task<bool> FileExistsAsync(string fileName)
        {
            throw new NotImplementedException();
        }

        public async Task<List<ChartDataInt>> CountByDateRangeAsync(DateTime startDate, DateTime endDate, int limit, int offset)
        {
            var startDateStr = Uri.EscapeDataString(startDate.ToString("yyyy-MM-dd"));
            var endDateStr = Uri.EscapeDataString(endDate.ToString("yyyy-MM-dd"));
            // Debug.WriteLine($"api/Product/count-by-date-range?startDate={startDateStr}&endDate={endDateStr}&limit={limit}&offset={offset}");
            var response = await HttpClient.GetAsync($"api/Product/count-by-date-range?startDate={startDateStr}&endDate={endDateStr}&limit={limit}&offset={offset}");
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var result = await response.Content.ReadFromJsonAsync<List<ChartDataInt>>();
                return result ?? [];
            }
            return [];
        }

        public async Task<List<ChartDataFloat>> TotalByDateRangeAsync(DateTime startDate, DateTime endDate, int limit, int offset)
        {
            var startDateStr = Uri.EscapeDataString(startDate.ToString("yyyy-MM-dd"));
            var endDateStr = Uri.EscapeDataString(endDate.ToString("yyyy-MM-dd"));
            var response = await HttpClient.GetAsync($"api/Product/total-by-date-range?startDate={startDateStr}&endDate={endDateStr}&limit={limit}&offset={offset}");
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var result = await response.Content.ReadFromJsonAsync<List<ChartDataFloat>>();
                return result ?? [];
            }

            return [];
        }

        public async Task<List<ChartDataFloat>> PercentageOfCountByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            var startDateStr = Uri.EscapeDataString(startDate.ToString("yyyy-MM-dd"));
            var endDateStr = Uri.EscapeDataString(endDate.ToString("yyyy-MM-dd"));
            var response = await HttpClient.GetAsync($"api/Product/percent-count-by-date-range?startDate={startDateStr}&endDate={endDateStr}");
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var result = await response.Content.ReadFromJsonAsync<List<ChartDataFloat>>();
                return result ?? [];
            }

            return [];
        }

        public async Task<List<ChartDataFloat>> PercentageOfTotalByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            var startDateStr = Uri.EscapeDataString(startDate.ToString("yyyy-MM-dd"));
            var endDateStr = Uri.EscapeDataString(endDate.ToString("yyyy-MM-dd"));
            var response = await HttpClient.GetAsync($"api/Product/percent-total-by-date-range?startDate={startDateStr}&endDate={endDateStr}");
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var result = await response.Content.ReadFromJsonAsync<List<ChartDataFloat>>();
                return result ?? [];
            }
            return [];
        }

        public async Task<List<ChartDataInt>> CountProductByDateRangeAsync(Guid productId, DateTime startDate, DateTime endDate, TimeRange timeRange)
        {
            var startDateStr = Uri.EscapeDataString(startDate.ToString("yyyy-MM-dd"));
            var endDateStr = Uri.EscapeDataString(endDate.ToString("yyyy-MM-dd"));
            var response = await HttpClient.GetAsync($"api/Product/product-count-by-date-range?startDate={startDateStr}&endDate={endDateStr}&productId={productId}&timeRange={timeRange}");
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var result = await response.Content.ReadFromJsonAsync<List<ChartDataInt>>();
                return result ?? [];
            }
            return [];
        }

        public async Task<List<ChartDataFloat>> TotalProductByDateRangeAsync(Guid productId, DateTime startDate, DateTime endDate, TimeRange timeRange)
        {
            var startDateStr = Uri.EscapeDataString(startDate.ToString("yyyy-MM-dd"));
            var endDateStr = Uri.EscapeDataString(endDate.ToString("yyyy-MM-dd"));
            var response = await HttpClient.GetAsync($"api/Product/product-total-by-date-range?startDate={startDateStr}&endDate={endDateStr}&productId={productId}&timeRange={timeRange}");
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var result = await response.Content.ReadFromJsonAsync<List<ChartDataFloat>>();
                return result ?? [];
            }
            return [];
        }
    }
}

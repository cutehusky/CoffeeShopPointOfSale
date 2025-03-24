
using System.Net.Http;

namespace CoffeeShopPointOfSale.Services.RestServices;

public class RestService
{
    protected HttpClient HttpClient;

    public RestService(HttpClient httpClient)
    {
        HttpClient = httpClient;
    }
}
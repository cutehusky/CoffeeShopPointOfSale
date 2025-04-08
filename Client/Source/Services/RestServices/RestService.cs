
using System.Diagnostics;
using System.IO;
using System.Net.Http;

namespace CoffeeShopPointOfSale.Services.RestServices;

public class RestService
{
    protected readonly HttpClient HttpClient;

    protected RestService(HttpClient httpClient)
    {
        HttpClient = httpClient;
    }
    
    protected static StreamContent GetStreamContent(Stream fileStream)
    {
        Debug.WriteLine(fileStream.Length);
        var streamContent = new StreamContent(fileStream);
        streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
        return streamContent;
    }
}
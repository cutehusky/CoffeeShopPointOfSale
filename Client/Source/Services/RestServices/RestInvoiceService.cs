using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.RestServices;

public class RestInvoiceService: RestService, IInvoiceService
{
    public RestInvoiceService(HttpClient httpClient) : base(httpClient)
    {
    }

    public Task<bool> Add(InvoiceDTO value)
    {
        throw new NotImplementedException();
    }

    public Task<List<InvoiceDTO>> GetAll(int offset, int limit)
    {
        throw new System.NotImplementedException();
    }

    public Task<InvoiceDTO?> GetById(Guid id)
    {
        throw new System.NotImplementedException();
    }

    public Task<bool> Update(InvoiceDTO newValue)
    {
        throw new System.NotImplementedException();
    }

    public Task<bool> DeleteById(Guid id)
    {
        throw new System.NotImplementedException();
    }
}
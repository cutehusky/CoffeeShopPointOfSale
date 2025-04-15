using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.MockServices;

public class MockInvoiceService: IInvoiceService
{
    public Task<bool> Add(InvoiceDTO value)
    {
        throw new NotImplementedException();
    }

    public Task<Tuple<List<InvoiceDTO>, int>> GetAll(int offset, int limit, int filter)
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

    Task<Tuple<List<InvoiceDTO>, int>> IInvoiceService.GetByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        throw new NotImplementedException();
    }
}
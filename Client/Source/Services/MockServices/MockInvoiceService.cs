using System.Collections.Generic;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.MockServices;

public class MockInvoiceService: IInvoiceService
{
    public List<InvoiceDTO> GetAll(int offset, int limit)
    {
        throw new System.NotImplementedException();
    }

    public InvoiceDTO? GetById(string id)
    {
        throw new System.NotImplementedException();
    }

    public void Update(InvoiceDTO newValue)
    {
        throw new System.NotImplementedException();
    }

    public void DeleteById(string id)
    {
        throw new System.NotImplementedException();
    }
}
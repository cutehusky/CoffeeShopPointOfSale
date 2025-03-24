using System.Collections.Generic;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.MockServices;

public class MockVoucherService: IVoucherService
{
    public List<VoucherDTO> GetAll(int offset, int limit)
    {
        throw new System.NotImplementedException();
    }

    public VoucherDTO? GetById(string id)
    {
        throw new System.NotImplementedException();
    }

    public void Update(VoucherDTO newValue)
    {
        throw new System.NotImplementedException();
    }

    public void DeleteById(string id)
    {
        throw new System.NotImplementedException();
    }
}
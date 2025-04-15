using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.MockServices;

public class MockVoucherService : IVoucherService
{
    public Task<bool> Add(VoucherDTO value)
    {
        throw new NotImplementedException();
    }

    public Task<Tuple<List<VoucherDTO>, int>> GetAll(int offset, int limit, int filter)
    {
        throw new System.NotImplementedException();
    }

    public Task<VoucherDTO?> GetById(Guid id)
    {
        throw new System.NotImplementedException();
    }

    public Task<bool> Update(VoucherDTO newValue)
    {
        throw new System.NotImplementedException();
    }

    public Task<bool> DeleteById(Guid id)
    {
        throw new System.NotImplementedException();
    }

    public Task<VoucherDTO?> GetByCode(string code)
    {
        throw new NotImplementedException();
    }
}
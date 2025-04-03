using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.MockServices;

public class MockProductService: IProductService
{
    public Task<bool> Add(ProductDTO value)
    {
        throw new NotImplementedException();
    }

    public Task<Tuple<List<ProductDTO>, int>> GetAll(int offset, int limit)
    {
        throw new System.NotImplementedException();
    }

    public Task<ProductDTO?> GetById(Guid id)
    {
        throw new System.NotImplementedException();
    }

    public Task<bool> Update(ProductDTO newValue)
    {
        throw new System.NotImplementedException();
    }

    public Task<bool> DeleteById(Guid id)
    {
        throw new System.NotImplementedException();
    }
}
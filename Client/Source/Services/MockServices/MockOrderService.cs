using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.MockServices;

public class MockOrderService: IOrderService
{
    public Task<bool> Add(OrderDTO value)
    {
        throw new NotImplementedException();
    }

    public Task<Tuple<List<OrderDTO>, int>> GetAll(int offset, int limit)
    {
        throw new System.NotImplementedException();
    }

    public Task<OrderDTO?> GetById(Guid id)
    {
        throw new System.NotImplementedException();
    }

    public Task<bool> Update(OrderDTO newValue)
    {
        throw new System.NotImplementedException();
    }

    public Task<bool> DeleteById(Guid id)
    {
        throw new System.NotImplementedException();
    }
}
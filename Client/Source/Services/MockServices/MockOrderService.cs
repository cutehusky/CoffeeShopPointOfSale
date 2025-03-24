using System.Collections.Generic;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.MockServices;

public class MockOrderService: IOrderService
{
    public List<OrderDTO> GetAll(int offset, int limit)
    {
        throw new System.NotImplementedException();
    }

    public OrderDTO? GetById(string id)
    {
        throw new System.NotImplementedException();
    }

    public void Update(OrderDTO newValue)
    {
        throw new System.NotImplementedException();
    }

    public void DeleteById(string id)
    {
        throw new System.NotImplementedException();
    }
}
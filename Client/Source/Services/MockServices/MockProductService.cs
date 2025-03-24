using System.Collections.Generic;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;

namespace CoffeeShopPointOfSale.Services.MockServices;

public class MockProductService: IProductService
{
    public List<ProductDTO> GetAll(int offset, int limit)
    {
        throw new System.NotImplementedException();
    }

    public ProductDTO? GetById(string id)
    {
        throw new System.NotImplementedException();
    }

    public void Update(ProductDTO newValue)
    {
        throw new System.NotImplementedException();
    }

    public void DeleteById(string id)
    {
        throw new System.NotImplementedException();
    }
}
using System.Collections.Generic;

namespace CoffeeShopPointOfSale.Services;

public interface IRepository<T>
{
    List<T> GetAll(int offset, int limit);
    T? GetById(string id);
    void Update(T newValue);
    void DeleteById(string id);
}
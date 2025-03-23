using System.Collections.Generic;

namespace CoffeeShopPointOfSale.Models.DAO;

public interface IDao<T>
{
    List<T> GetAll(int offset, int limit);
    T? GetById(string id);
    void Update(T newValue);
    void DeleteById(string id);
}
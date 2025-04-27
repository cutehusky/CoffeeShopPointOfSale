using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CoffeeShopPointOfSale.Services;

public interface IRepository<T>
{
    Task<bool> Add(T value);
    Task<Tuple<List<T>, int>> GetAll(int offset, int limit, int filter);
    Task<T?> GetById(Guid id);
    Task<bool> Update(T newValue);
    Task<bool> DeleteById(Guid id);
}
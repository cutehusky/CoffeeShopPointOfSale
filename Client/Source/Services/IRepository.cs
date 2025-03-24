using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CoffeeShopPointOfSale.Services;

public interface IRepository<T>
{
    Task<bool> Add(T value);
    Task<List<T>> GetAll(int offset, int limit);
    Task<T?> GetById(Guid id);
    Task<bool> Update(T newValue);
    Task<bool> DeleteById(Guid id);
}
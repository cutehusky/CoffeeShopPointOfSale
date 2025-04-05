using System.Collections.Generic;

namespace CoffeeShopPointOfSale.ViewModels;

public interface ICollectionViewModel<TDTO>
{
    void Add(TDTO item);
    void Add(IEnumerable<TDTO> items);
    void Clear();
    void Update(int index, TDTO item);
    void RemoveAt(int index);
}
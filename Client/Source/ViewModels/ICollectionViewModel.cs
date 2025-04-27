using System.Collections.Generic;

namespace CoffeeShopPointOfSale.ViewModels;

public interface ICollectionViewModel<TDTO>
{
    void Add(IEnumerable<TDTO> items);
    void Clear();
}
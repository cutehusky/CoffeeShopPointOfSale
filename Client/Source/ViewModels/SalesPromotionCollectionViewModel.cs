using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using DTO;

namespace CoffeeShopPointOfSale.ViewModels;

public class SalesPromotionCollectionViewModel: ICollectionViewModel<SalesPromotionDTO>
{
    public ObservableCollection<SalesPromotionViewModel> SalesPromotions { get; set; } = new();

    public void Add(IEnumerable<SalesPromotionDTO> items)
    {
        foreach (var item in items)
        {
            SalesPromotions.Add(SalesPromotionViewModel.FromDTO(item));
        }
    }

    public void Clear()
    {
        SalesPromotions.Clear();
    }
}
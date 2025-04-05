using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using DTO;

namespace CoffeeShopPointOfSale.ViewModels;

public class VoucherCollectionViewModel: ICollectionViewModel<VoucherDTO>
{
    public ObservableCollection<VoucherViewModel> Vouchers { get; set; } = new();
    
    public void Add(VoucherDTO item)
    {
        Vouchers.Add(VoucherViewModel.FromDTO(item));
    }

    public void Add(IEnumerable<VoucherDTO> items)
    {
        foreach (var item in items)
        {
            Vouchers.Add(VoucherViewModel.FromDTO(item));
        }
    }

    public void Clear()
    {
        Vouchers.Clear();
    }

    public void Update(int index, VoucherDTO item)
    {
        throw new NotImplementedException();
    }

    public void RemoveAt(int index)
    {
        Vouchers.RemoveAt(index);
    }
}
using DTO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class OrderCollectionViewModel
    {
        public ObservableCollection<OrderViewModel> Orders { get; set; } = new();
        

        public void Add(List<OrderDTO> orders)
        {
            foreach (var order in orders)
            {
                Orders.Add(OrderViewModel.FromDTO(order));
            }
        }

        public void Clear()
        {
            Orders.Clear();
        }
    }
}

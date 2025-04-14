using DTO;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class OrderCollectionViewModel
    {
        public ObservableCollection<OrderViewModel> Orders { get; set; } = new();

        public void Add(OrderDTO orderDto)
        {
            Orders.Add(OrderViewModel.FromDTO(orderDto));
        }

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

        public void Update(int idx, OrderDTO orderDto)
        {
            Orders[idx].OrderId = orderDto.OrderId;
            Orders[idx].OrderStatus = orderDto.Status ?? OrderStatus.Pending;
            Orders[idx].OrderCreatedAt = orderDto.CreatedAt ?? DateTime.Now;
            Orders[idx].OrderPrice = orderDto.TotalPrice?.ToString() ?? "0";
            Orders[idx].CustomerName = orderDto.CustomerName ?? "";
            Orders[idx].CustomerTable = orderDto.CustomerTable?.ToString() ?? "";
        }

        public void RemoveAt(int idx)
        {
            Orders.RemoveAt(idx);
        }
    }
}

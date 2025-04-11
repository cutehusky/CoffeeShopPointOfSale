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
            Orders.Add(new OrderViewModel()
            {
                OrderId = orderDto.OrderId,
                OrderStatus = orderDto.Status ?? OrderStatus.Pending,
                OrderCreatedAt = orderDto.CreatedAt ?? DateTime.Now,
                OrderPrice = orderDto.TotalPrice?.ToString() ?? "0",
            });
        }

        public void Add(List<OrderDTO> orders)
        {
            foreach (var order in orders)
            {
                Orders.Add(new OrderViewModel()
                {
                    OrderId = order.OrderId,
                    OrderStatus = order.Status ?? OrderStatus.Pending,
                    OrderCreatedAt = order.CreatedAt ?? DateTime.Now,
                    OrderPrice = order.TotalPrice?.ToString() ?? "0",
                });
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

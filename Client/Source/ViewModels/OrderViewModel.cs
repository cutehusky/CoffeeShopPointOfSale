using DTO;
using System;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class OrderViewModel : ViewModelBase
    {
        private Guid _orderId;
        private string _status = "";
        private DateTime _orderCreatedAt = DateTime.UtcNow;
        private string? _orderPriceBeforeTax = "";
        private string? _orderPrice = "";
        private string _customerName = "";
        private string _customerTable = "";

        public Guid OrderId
        {
            get => _orderId;
            set => SetProperty(ref _orderId, value);
        }

        public string Status
        {
            get => _status;
            set => SetProperty(ref _status, value);
        }

        public DateTime OrderCreatedAt
        {
            get => _orderCreatedAt;
            set => SetProperty(ref _orderCreatedAt, value);
        }

        public string OrderPriceBeforeTax
        {
            get => _orderPriceBeforeTax;
            set => SetProperty(ref _orderPriceBeforeTax, value);
        }

        public string OrderPrice
        {
            get => _orderPrice;
            set => SetProperty(ref _orderPrice, value);
        }

        public string CustomerName
        {
            get => _customerName;
            set => SetProperty(ref _customerName, value);
        }

        public string CustomerTable
        {
            get => _customerTable;
            set => SetProperty(ref _customerTable, value);
        }
        public static OrderViewModel FromDTO(OrderDTO orderDto)
        {
            return new OrderViewModel()
            {
                OrderId = orderDto.OrderId,
                CustomerName = orderDto.CustomerName ?? "",
                CustomerTable = orderDto.CustomerTable ?? "",
                OrderCreatedAt = orderDto.CreatedAt ?? DateTime.Now,
                Status = orderDto.Status?.ToString() ?? OrderStatus.Pending.ToString(),
                OrderPriceBeforeTax = "0",
                OrderPrice = orderDto.TotalPrice?.ToString() ?? "0"
            };
        }

        public OrderDTO ToDTO()
        {
            return new OrderDTO()
            {
                OrderId = OrderId,
                CustomerName = CustomerName,
                CustomerTable = "Table " + CustomerTable,
                CreatedAt = OrderCreatedAt,
                Status = OrderStatus.Pending,
                //TotalPrice = float.TryParse(OrderPrice, out var price) ? price : 0
            };
        }

        public string GetFormattedOrderCreatedAt()
        {
            return OrderCreatedAt.ToString("HH:mm:ss");
        }
    }
}

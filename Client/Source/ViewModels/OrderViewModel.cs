using System;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class OrderViewModel : ViewModelBase
    {
        private Guid _orderId;
        private string _orderStatus = "";
        private DateTime _orderCreatedAt = DateTime.Now;
        private string? _orderPriceBeforeTax = "";
        private string? _orderPrice = "";
        private string _customerName = "";
        private string _customerTable = "";

        public Guid OrderId
        {
            get => _orderId;
            set => SetProperty(ref _orderId, value);
        }

        public string OrderStatus
        {
            get => _orderStatus;
            set => SetProperty(ref _orderStatus, value);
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
    }
}

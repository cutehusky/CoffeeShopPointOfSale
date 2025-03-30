using System;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class OrderViewModel : ViewModelBase
    {
        private Guid _orderId;
        private string _orderStatus = "";
        private DateTime _orderCreatedAt = DateTime.Now;
        private string _orderPrice = "";
        private string _orderEditIcon = "";
        private string _orderDeleteIcon = "";
        private string _orderCompleteIcon = "";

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

        public string OrderPrice
        {
            get => _orderPrice;
            set => SetProperty(ref _orderPrice, value);
        }

        public string OrderEditIcon
        {
            get => _orderEditIcon;
            set => SetProperty(ref _orderEditIcon, value);
        }

        public string OrderDeleteIcon
        {
            get => _orderDeleteIcon;
            set => SetProperty(ref _orderDeleteIcon, value);
        }

        public string OrderCompleteIcon
        {
            get => _orderCompleteIcon;
            set => SetProperty(ref _orderCompleteIcon, value);
        }
    }
}

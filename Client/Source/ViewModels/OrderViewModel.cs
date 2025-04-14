using DTO;
using System;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class OrderViewModel : ViewModelBase
    {
        private Guid _orderId;
        private OrderStatus _orderStatus = OrderStatus.Pending;
        private DateTime _orderCreatedAt = DateTime.Now;
        private string? _orderPriceBeforeTax = "";
        private string? _orderPrice = "";
        private string _customerName = "";
        private string _customerTable = "";
        private string _taxPrice = "";
        private string _discountAmount = "";
        private string _timeNeeded = "";

        private VoucherDTO _selectedVoucher;
        private string _appliedVoucherCode = "";


        public Guid OrderId
        {
            get => _orderId;
            set => SetProperty(ref _orderId, value);
        }

        public OrderStatus OrderStatus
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

        public string TaxPrice
        {
            get => _taxPrice;
            set => SetProperty(ref _taxPrice, value);
        }

        public string DiscountAmount
        {
            get => _discountAmount;
            set => SetProperty(ref _discountAmount, value);
        }

        public string TimeNeeded
        {
            get => _timeNeeded;
            set => SetProperty(ref _timeNeeded, value);
        }

        public VoucherDTO SelectedVoucher
        {
            get => _selectedVoucher;
            set => SetProperty(ref _selectedVoucher, value);
        }

        public string AppliedVoucherCode
        {
            get => _appliedVoucherCode;
            set => SetProperty(ref _appliedVoucherCode, value);
        }
        public static OrderViewModel FromDTO(OrderDTO orderDto)
        {
            return new OrderViewModel()
            {
                OrderId = orderDto.OrderId,
                CustomerName = orderDto.CustomerName ?? "",
                CustomerTable = orderDto.CustomerTable ?? "",
                OrderCreatedAt = orderDto.CreatedAt ?? DateTime.Now,
                OrderStatus = orderDto.Status ?? OrderStatus.Pending,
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

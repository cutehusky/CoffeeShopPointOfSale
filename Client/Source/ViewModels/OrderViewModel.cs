using DTO;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class OrderViewModel : ViewModelBase
    {
        private Guid _orderId;
        private OrderStatus _orderStatus = OrderStatus.Pending;
        private DateTime _orderCreatedAt = DateTime.Now;
        private string _customerName = "";
        private string _customerTable = "";
        private float _discountAmount;

        private VoucherDTO? _selectedVoucher;
        private string _appliedVoucherCode = "";
        private float _tax = 0.1f;
        private float _serviceCharge = 0.05f;
        public ObservableCollection<DetailedOrderViewModel> Products { get; } = new();

        public OrderViewModel()
        {
            Products.CollectionChanged += (s, e) =>
            {
                UpdateDiscount();
                NotifyPropertyChanged(nameof(OrderPriceBeforeTax));
                NotifyPropertyChanged(nameof(TimeNeeded));
            };

            Products.CollectionChanged += (s, e) =>
            {
                if (e.NewItems != null)
                {
                    foreach (DetailedOrderViewModel item in e.NewItems)
                    {
                        item.PropertyChanged += DetailedOrder_PropertyChanged;
                    }
                }

                if (e.OldItems != null)
                {
                    foreach (DetailedOrderViewModel item in e.OldItems)
                    {
                        item.PropertyChanged -= DetailedOrder_PropertyChanged;
                    }
                }

                UpdateDiscount();
                NotifyPropertyChanged(nameof(OrderPriceBeforeTax));
                NotifyPropertyChanged(nameof(TimeNeeded));
            };
        }

        private void DetailedOrder_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            // Refresh totals when any property in a DetailedOrderViewModel changes
            if (e.PropertyName == nameof(DetailedOrderViewModel.Quantity) ||
                e.PropertyName == nameof(DetailedOrderViewModel.Price))
            {
                UpdateDiscount();
                NotifyPropertyChanged(nameof(OrderPriceBeforeTax));
                NotifyPropertyChanged(nameof(TimeNeeded));
            }
        }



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

        public float OrderPriceBeforeTax => Products.Sum(detail => detail.TotalPrice);

        public float OrderPriceAfterDiscount => Math.Max(0, OrderPriceBeforeTax - DiscountAmount);

        public float OrderPrice => (OrderPriceAfterDiscount + TaxPrice + ServiceChargePrice);

        public float TaxPrice => Tax * OrderPriceAfterDiscount;

        public float ServiceChargePrice => ServiceCharge * OrderPriceAfterDiscount;

        public int TimeNeeded => Products.Sum(detail => detail.Quantity * detail.EstimatedPrepTime);

        // TODO: Handle this in client (UI to add/update, and show in table)
        public float Tax
        {
            get => _tax;
            set
            {
                SetProperty(ref _tax, value);
                NotifyPropertyChanged(nameof(TaxPrice));
                NotifyPropertyChanged(nameof(OrderPrice));
            }
        }

        // TODO: Handle this in client (UI to add/update, and show in table)
        public float ServiceCharge
        {
            get => _serviceCharge;
            set
            {
                SetProperty(ref _serviceCharge, value);
                NotifyPropertyChanged(nameof(ServiceChargePrice));
                NotifyPropertyChanged(nameof(OrderPrice));
            }
        }

        public float DiscountAmount
        {
            get => _discountAmount;
            private set
            {
                SetProperty(ref _discountAmount, value);
                NotifyPropertyChanged(nameof(OrderPriceAfterDiscount));
                NotifyPropertyChanged(nameof(OrderPrice));
                NotifyPropertyChanged(nameof(TaxPrice));
                NotifyPropertyChanged(nameof(ServiceChargePrice));
            }
        }

        public VoucherDTO? SelectedVoucher
        {
            get => _selectedVoucher;
            set
            {
                SetProperty(ref _selectedVoucher, value);
                _appliedVoucherCode = value?.Code ?? "";
                NotifyPropertyChanged(nameof(AppliedVoucherCode));
                UpdateDiscount();
            }
        }

        public string AppliedVoucherCode => _appliedVoucherCode;

        /// <summary>
        /// Calculate the discount amount based on total price before tax and service charge.
        /// </summary>
        private void UpdateDiscount()
        {
            var discount = 0f;
            if (SelectedVoucher != null)
            {
                var voucher = SelectedVoucher;
                if (voucher.DiscountAmount is > 0)
                    discount += voucher.DiscountAmount.Value;
                if (voucher.DiscountPercent is > 0)
                    discount += OrderPriceBeforeTax * (voucher.DiscountPercent.Value / 100f);
            }
            DiscountAmount = discount;
        }

        public static OrderViewModel FromDTO(OrderDTO orderDto)
        {
            var vm = new OrderViewModel()
            {
                OrderId = orderDto.OrderId,
                CustomerName = orderDto.CustomerName ?? "",
                CustomerTable = orderDto.CustomerTable ?? "",
                Tax = orderDto.Tax ?? 0.1f,
                ServiceCharge = orderDto.ServiceCharge ?? 0.05f,
                OrderCreatedAt = orderDto.CreatedAt ?? DateTime.Now,
                OrderStatus = orderDto.Status ?? OrderStatus.Pending,
                DiscountAmount = orderDto.DiscountApplied ?? 0,
                SelectedVoucher = orderDto.AppliedVoucher,
            };

            if (orderDto.OrderDetails == null)
                return vm;

            foreach (var product in orderDto.OrderDetails)
            {
                var productViewModel = new DetailedOrderViewModel
                {
                    ProductId = product.ProductId,
                    Price = product.Price,
                    Name = product.Product?.Name ?? "",
                    Quantity = product.Quantity,
                    EstimatedPrepTime = product.Product?.EstimatedPrepTime ?? 0,
                };
                vm.Products.Add(productViewModel);
            }
            return vm;
        }

        public OrderDTO ToDTO()
        {
            return new OrderDTO()
            {
                OrderId = OrderId,
                CustomerName = CustomerName,
                CustomerTable = CustomerTable,
                AppliedVoucherId = SelectedVoucher?.VoucherId ?? Guid.Empty,
                Tax = Tax,
                ServiceCharge = ServiceCharge,
                Status = OrderStatus,
                DiscountApplied = DiscountAmount, // Verify in backend
                OrderDetails = Products.Select(product => new OrderDetailDTO
                {
                    ProductId = product.ProductId,
                    Price = product.Price,
                    Quantity = product.Quantity
                }).ToList(),
            };
        }
    }
}

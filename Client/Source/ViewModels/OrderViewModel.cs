using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.Services;
using DTO;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;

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
        public FullObservableCollection<DetailedOrderViewModel> Products { get; } = new();
        private readonly ISalesPromotionService _promotionService = ServicesProvider.GetService<ISalesPromotionService>();

        public OrderViewModel()
        {
            Products.CollectionChanged += (s, e) =>
            {
                UpdateDiscount();
                OnPropertyChanged(nameof(OrderPriceBeforeTax));
                OnPropertyChanged(nameof(TimeNeeded));
            };
            Products.CollectionItemChanged += (s, e) =>
            {
                UpdateDiscount();
                OnPropertyChanged(nameof(OrderPriceBeforeTax));
                OnPropertyChanged(nameof(TimeNeeded));
            };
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
                if (!float.IsNaN(value))
                {
                    if (value < 0)
                        value = 0;
                    SetProperty(ref _tax, value);
                    OnPropertyChanged(nameof(TaxPrice));
                    OnPropertyChanged(nameof(OrderPrice));
                }
            }
        }

        // TODO: Handle this in client (UI to add/update, and show in table)
        public float ServiceCharge
        {
            get => _serviceCharge;
            set
            {
                if (!float.IsNaN(value))
                {
                    if (value < 0)
                        value = 0;
                    SetProperty(ref _serviceCharge, value);
                    OnPropertyChanged(nameof(ServiceChargePrice));
                    OnPropertyChanged(nameof(OrderPrice));
                }
            }
        }

        public float DiscountAmount
        {
            get => _discountAmount;
            private set
            {
                if (!float.IsNaN(value))
                {
                    if (value < 0)
                        value = 0;
                    SetProperty(ref _discountAmount, value);
                    OnPropertyChanged(nameof(OrderPriceAfterDiscount));
                    OnPropertyChanged(nameof(OrderPrice));
                    OnPropertyChanged(nameof(TaxPrice));
                    OnPropertyChanged(nameof(ServiceChargePrice));
                }
            }
        }

        public VoucherDTO? SelectedVoucher
        {
            get => _selectedVoucher;
            set
            {
                SetProperty(ref _selectedVoucher, value);
                _appliedVoucherCode = value?.Code ?? "";
                OnPropertyChanged(nameof(AppliedVoucherCode));
                UpdateDiscount();
            }
        }

        public string AppliedVoucherCode => _appliedVoucherCode;

        public string AppliedPromotionsDescription
        {
            get
            {
                return Task.Run(async () =>
                {
                    var activePromotions = await GetActivePromotions();
                    return string.Join("\n", activePromotions
                        .Where(IsPromotionApplicable)
                        .Select(p => p.Name));
                }).Result;
            }
        }


        /// <summary>
        /// Calculate the discount amount based on total price before tax and service charge.
        /// </summary>

        private async void UpdateDiscount()
        {
            if (OrderStatus != OrderStatus.Pending)
                return;

            var discount = 0f;

            if (SelectedVoucher != null)
            {
                if (SelectedVoucher.DiscountAmount is > 0)
                    discount += SelectedVoucher.DiscountAmount.Value;
                if (SelectedVoucher.DiscountPercent is > 0)
                    discount += OrderPriceBeforeTax * (SelectedVoucher.DiscountPercent.Value / 100f);
            }

            var activePromotions = await GetActivePromotions();
            foreach (var promotion in activePromotions)
            {
                if (IsPromotionApplicable(promotion))
                {
                    discount += CalculatePromotionDiscount(promotion);
                }
            }

            // Prevent negative prices
            DiscountAmount = Math.Min(discount, OrderPriceBeforeTax); 
        }

        private async Task<List<SalesPromotionDTO>> GetActivePromotions()
        {
            try
            {
                var result = await _promotionService.GetAll(0, int.MaxValue, (int)PromotionStatusFilter.Active);
                return result.Item1;
            }
            catch
            {
                return new List<SalesPromotionDTO>();
            }
        }

        private bool IsPromotionApplicable(SalesPromotionDTO promotion)
        {
            return promotion.PromotionType switch
            {
                PromotionType.MinCount => CheckMinCountPromotion(promotion),
                PromotionType.Product => CheckProductPromotion(promotion),
                _ => false
            };
        }

        private bool CheckMinCountPromotion(SalesPromotionDTO promotion)
        {
            // Check minimum order amount requirement
            if (promotion.MinOrderAmount.HasValue &&
                OrderPriceBeforeTax < promotion.MinOrderAmount.Value)
            {
                return false;
            }
            return true;
        }

        private bool CheckProductPromotion(SalesPromotionDTO promotion)
        {
            if (promotion.ProductRequired == null) return true;

            foreach (var required in promotion.ProductRequired)
            {
                var productInOrder = Products.FirstOrDefault(p => p.ProductId == required.Item1);
                if (productInOrder == null || productInOrder.Quantity < required.Item2)
                    return false;
            }
            return true;
        }

        private float CalculatePromotionDiscount(SalesPromotionDTO promotion)
        {
            float discount = 0;

            if (promotion.DiscountAmount.HasValue)
                discount += promotion.DiscountAmount.Value;

            if (promotion.DiscountPercent.HasValue)
                discount += OrderPriceBeforeTax * (promotion.DiscountPercent.Value / 100f);

            return discount;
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
                    Name = product.Product?.Name ?? "Removed Product",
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

using Microsoft.UI.Xaml.Controls;
using CoffeeShopPointOfSale.ViewModels;
using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.Services.MockServices;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using DTO;
using System.Linq;
using CoffeeShopPointOfSale.Views.Components;
using Microsoft.UI.Xaml;
using System.Diagnostics;

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class DetailedOrderPage : Page
    {
        private Guid _orderId { get; set; }
        private int _currentProductIndex { get; set; } = -1;
        private List<ProductDTO> _products { get; set; } = new();
        private OrderDTO _order { get; set; } = new();

        public OrderViewModel CurrentOrder { get; set; } = new();
        public ObservableCollection<DetailedOrderViewModel> Products { get; } = new ObservableCollection<DetailedOrderViewModel>();

        private float _tax { get; set; } = 1.1f;

        public IEnumerable<OrderStatus> OrderStatusOptions => Enum.GetValues(typeof(OrderStatus)).Cast<OrderStatus>();

        public DetailedOrderPage()
        {
            this.InitializeComponent();
        }

        protected override void OnNavigatedTo(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is Guid orderId)
            {
                this._orderId = orderId;
            }

            _ = Load();
        }

        public async Task Load()
        {
            if (this._orderId == Guid.Empty)
            {
                return;
            }

            var orderService = ServicesProvider.GetService<IOrderService>()!;
            _order = await orderService.GetById(this._orderId);
            var products = _order.OrderDetails;
            var productService = ServicesProvider.GetService<IProductService>()!;
            this._products = (await productService.GetAll(0, 0)).Item1;


            if (_order != null)
            {
                CurrentOrder.OrderId = _order.OrderId;
                CurrentOrder.OrderStatus = _order.Status ?? OrderStatus.Pending;
                CurrentOrder.OrderCreatedAt = _order.CreatedAt ?? new DateTime();
                CurrentOrder.OrderPrice = _order.TotalPrice.ToString() ?? "0";
                CurrentOrder.CustomerName = _order.CustomerName ?? "";
                CurrentOrder.CustomerTable = _order.CustomerTable ?? "";
                CurrentOrder.OrderPriceBeforeTax = (_order.TotalPrice / this._tax).ToString() ?? "0";
                CurrentOrder.TaxPrice = (float.Parse(CurrentOrder.OrderPrice) - float.Parse(CurrentOrder.OrderPriceBeforeTax)).ToString();
                CurrentOrder.TimeNeeded = _order.OrderDetails
                    .Sum(detail => _products
                        .FirstOrDefault(product => product.ProductId == detail.ProductId)?.EstimatedPrepTime * detail.Quantity ?? 0)
                    .ToString();
            }

            foreach (var product in products)
            {
                var productViewModel = new DetailedOrderViewModel
                {
                    ProductId = product.ProductId,
                    Price = product.Price,
                    Name = product.Product.Name,
                    Quantity = product.Quantity,
                    TotalPrice = (product.Price * product.Quantity).ToString()
                };
                this.Products.Add(productViewModel);
            }

        }

        private void OrderDataGrid_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem != null)
            {
                DelButton.IsEnabled = true;
            }
            else
            {
                DelButton.IsEnabled = false;
            }
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var addProductDialog = new ProductOrderDialog
            {
                Title = "Thêm sản phẩm vào đơn hàng",
                XamlRoot = this.XamlRoot,
                CustomPrimaryButtonText = "Thêm",
                CustomCloseButtonText = "Hủy",
                SelectedProduct = new DetailedOrderViewModel(),
            };

            addProductDialog.ButtonOkClick += (value) =>
            {
                var addProduct = (DetailedOrderViewModel)value;
                bool productExistsInOrder = false;

                // Check if product exists in the current order's details
                foreach (var existingDetail in _order.OrderDetails)
                {
                    if (existingDetail.ProductId == addProduct.ProductId)
                    {
                        existingDetail.Quantity += addProduct.Quantity;
                        productExistsInOrder = true;
                        break;
                    }
                }

                if (!productExistsInOrder)
                {
                    _order.OrderDetails.Add(new OrderDetailDTO
                    {
                        ProductId = addProduct.ProductId,
                        Quantity = addProduct.Quantity,
                        Price = addProduct.Price
                    });
                }

                // Updates existing ViewModel instead of adding a new one
                var existingProductVm = Products.FirstOrDefault(p => p.ProductId == addProduct.ProductId);
                if (existingProductVm != null)
                {
                    existingProductVm.Quantity += addProduct.Quantity;
                    existingProductVm.TotalPrice = (existingProductVm.Price * existingProductVm.Quantity).ToString();
                }
                else
                {
                    Products.Add(new DetailedOrderViewModel
                    {
                        ProductId = addProduct.ProductId,
                        Name = addProduct.Name,
                        Quantity = addProduct.Quantity,
                        Price = addProduct.Price,
                        TotalPrice = (addProduct.Price * addProduct.Quantity).ToString()
                    });
                }

                CurrentOrder.TimeNeeded = _order.OrderDetails
                    .Sum(detail => _products
                        .FirstOrDefault(product => product.ProductId == detail.ProductId)?.EstimatedPrepTime * detail.Quantity ?? 0)
                    .ToString();

                UpdatePriceOfOrder(_order);
            };

            await addProductDialog.ShowAsync();
        }
        private async void DeleteButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem == null)
            {
                return;
            }

            var orderService = ServicesProvider.GetService<IOrderService>()!;
            var idx = ProductsDataGrid.SelectedIndex;
            var orderId = this._orderId;

            var order = await orderService.GetById(orderId);

            if (order != null)
            {
                var updatedOrderDetails = order.OrderDetails.Where((p, i) => i != idx).ToList();
                order.OrderDetails = updatedOrderDetails;

                UpdatePriceOfOrder(order);

                var res = await orderService.Update(order);

                if (res)
                {
                    Products.RemoveAt(idx);
                }
                else
                {
                    // TODO: show error message
                }
            }
        }
        private async void NewOrder_ClickAsync(object sender, RoutedEventArgs e)
        {
            var orderService = ServicesProvider.GetService<IOrderService>()!;

            _order.OrderDetails.Clear();
            foreach (var productVm in Products)
            {
                _order.OrderDetails.Add(new OrderDetailDTO
                {
                    ProductId = productVm.ProductId,
                    Quantity = productVm.Quantity,
                    Price = productVm.Price
                });
            }
            _order.Status = CurrentOrder.OrderStatus;
            _order.TotalPrice = float.Parse(CurrentOrder.OrderPrice);
            _order.CustomerName = CurrentOrder.CustomerName;
            _order.CustomerTable = CurrentOrder.CustomerTable;

            var success = await orderService.Update(_order);
            if (success)
            {
                Frame.Navigate(typeof(OrderManagementPage));
            }
            else
            {
                // Handle error
            }
        }

        private async void ApplyVoucher_Click(object sender, RoutedEventArgs e)
        {
            var voucherDialog = new VoucherOrderDialog
            {
                XamlRoot = this.XamlRoot,
                Title = "Áp dụng mã khuyến mãi",
                CustomPrimaryButtonText = "Thêm",
                CustomCloseButtonText = "Hủy",
                SelectedVoucher = new VoucherDTO()

            };

            voucherDialog.ButtonOkClick += async (value) =>
            {
                var voucherService = ServicesProvider.GetService<IVoucherService>()!;
                VoucherDTO voucher = null;

                // Check which selection method was used
                if (value != null)
                {
                    voucher = value as VoucherDTO;
                }
                else if (!string.IsNullOrEmpty(voucherDialog.EnteredCode))
                {
                    // TODO: Handle validating voucher by code
                    //voucher = await voucherService.Get(voucherDialog.EnteredCode);
                    //voucher = voucherDialog.SelectedVoucher;

                }

                if (voucher != null && await ValidateVoucher(voucher))
                {
                    CurrentOrder.SelectedVoucher = voucher;
                    CurrentOrder.AppliedVoucherCode = voucher.Code;
                    UpdatePriceOfOrder(_order);

                    // Update voucher usage count
                    //await voucherService.RecordVoucherUsage(voucher.VoucherId);
                }
            };

            await voucherDialog.ShowAsync();
        }

        private async Task<bool> ValidateVoucher(VoucherDTO voucher)
        {
            if (voucher == null)
            {
                ShowError("Mã khuyến mãi không tồn tại");
                return false;
            }

            var now = DateTime.Now;
            if (voucher.ExpirationDate < now)
            {
                ShowError("Mã khuyến mãi đã hết hạn");
                return false;
            }

            if (voucher.IsUnlimited.HasValue && !voucher.IsUnlimited.Value && voucher.UsedCount >= voucher.MaxUseCount)
            {
                ShowError("Mã khuyến mãi đã hết lượt sử dụng");
                return false;
            }

            return true;
        }

        private void ShowError(string message)
        {
            DispatcherQueue.TryEnqueue(() =>
            {
                var dialog = new ContentDialog
                {
                    XamlRoot = this.XamlRoot,
                    Title = "Lỗi",
                    Content = message,
                    CloseButtonText = "OK"
                };
                dialog.ShowAsync();
            });
        }

        private void UpdatePriceOfOrder(OrderDTO orderDto)
        {
            float originalPrice = orderDto.OrderDetails.Sum(p => p.Price * p.Quantity);
            float taxAmount = originalPrice * (_tax - 1);
            float totalBeforeDiscount = originalPrice * _tax;

            // Calculate discount
            float discount = 0;
            if (CurrentOrder.SelectedVoucher != null)
            {
                var voucher = CurrentOrder.SelectedVoucher;

                // Apply discount based on type
                if (voucher.DiscountAmount.HasValue)
                {
                    discount = Math.Min(voucher.DiscountAmount.Value, totalBeforeDiscount);
                }
                else if (voucher.DiscountPercent.HasValue)
                {
                    discount = totalBeforeDiscount * (voucher.DiscountPercent.Value / 100);
                }
            }

            CurrentOrder.OrderPriceBeforeTax = originalPrice.ToString("N2");
            CurrentOrder.TaxPrice = taxAmount.ToString("N2");
            CurrentOrder.DiscountAmount = discount.ToString("N2");
            CurrentOrder.OrderPrice = (totalBeforeDiscount - discount).ToString("N2");
        }
    }
}

using Microsoft.UI.Xaml.Controls;
using CoffeeShopPointOfSale.ViewModels;
using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using System.Threading.Tasks;
using System;
using System.Collections.ObjectModel;
using DTO;
using System.Linq;
using CoffeeShopPointOfSale.Views.Components;
using Microsoft.UI.Xaml;

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class DetailedOrderPage : Page
    {
        public ObservableCollection<ProductDTO> AvailableProducts { get; set; } = new();

        public OrderViewModel CurrentOrder { get; set; } = new();
        
        public DetailedOrderPage()
        {
            this.InitializeComponent();
        }

        protected override async void OnNavigatedTo(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is OrderViewModel orderViewModel)
            {
                CurrentOrder = orderViewModel;
                if (CurrentOrder.OrderStatus != OrderStatus.Pending)
                {
                    DelButton.IsEnabled = false;
                    IncreaseButton.IsEnabled = false;
                    DecreaseButton.IsEnabled = false;
                    AddButton.IsEnabled = false;
                    VoucherButton.IsEnabled = false;
                    NewOrderButton.IsEnabled = false;
                } 
                else
                {
                    DelButton.IsEnabled = true;
                    IncreaseButton.IsEnabled = true;
                    DecreaseButton.IsEnabled = true;
                    AddButton.IsEnabled = true;
                    VoucherButton.IsEnabled = true;
                    NewOrderButton.IsEnabled = true;
                }
                await LoadProducts(0, 0);
            }
        }

        private async Task LoadProducts(int offset, int limit)
        {
            var productService = ServicesProvider.GetService<IProductService>()!;
            var res = await productService.GetAll(offset, limit,
                (int) ProductStatusFilter.Available);
            AvailableProducts.Clear();

            foreach (var productDto in res.Item1)
            {
                AvailableProducts.Add(productDto);
            }
        }

        private void OrderDataGrid_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CurrentOrder.OrderStatus != OrderStatus.Pending)
            {
                DelButton.IsEnabled = false;
                IncreaseButton.IsEnabled = false;
                DecreaseButton.IsEnabled = false;
                return;
            }
            DelButton.IsEnabled = ProductsDataGrid.SelectedItem != null;
            IncreaseButton.IsEnabled = ProductsDataGrid.SelectedItem != null;
            DecreaseButton.IsEnabled = ProductsDataGrid.SelectedItem != null;
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var addProductDialog = new ProductOrderDialog
            {
                Title = "Thêm sản phẩm vào đơn hàng",
                XamlRoot = XamlRoot,
                CustomPrimaryButtonText = "Thêm",
                CustomCloseButtonText = "Hủy",
                SelectedProduct = new DetailedOrderViewModel(),
                AvailableProducts = AvailableProducts
            };

            addProductDialog.ButtonOkClick += (value) =>
            {
                var addProduct = (DetailedOrderViewModel)value;

                // Updates existing ViewModel instead of adding a new one
                var existingProductVm = CurrentOrder.Products.FirstOrDefault(p => p.ProductId == addProduct.ProductId);
                if (existingProductVm != null)
                {
                    existingProductVm.Quantity += addProduct.Quantity;
                }
                else
                {
                    CurrentOrder.Products.Add(addProduct);
                }
            };

            await addProductDialog.ShowAsync();
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem == null)
                return;
            var idx = ProductsDataGrid.SelectedIndex;
            CurrentOrder.Products.RemoveAt(idx);
        }

        private async void NewOrder_ClickAsync(object sender, RoutedEventArgs e)
        {
            var orderService = ServicesProvider.GetService<IOrderService>()!;
            
            if (CurrentOrder.OrderStatus != OrderStatus.Pending)
            {
                ShowError("Không thể sửa đơn hàng đang được xử lý");
                return;
            }
            
            if (CurrentOrder.Products.Count == 0)
            {
                ShowError("Đơn hàng không có sản phẩm nào");
                return;
            }
            
            var orderDto = CurrentOrder.ToDTO();
            orderDto.Status = OrderStatus.Processing;
            var success = await orderService.Update(orderDto);
            if (success)
            {
                Frame.Navigate(typeof(OrderManagement));
            }
            else
            {
                ShowError("Lỗi khi xuất đơn đơn hàng");
            }
        }

        private async void ApplyVoucher_Click(object sender, RoutedEventArgs e)
        {
            var voucherDialog = new VoucherOrderDialog
            {
                XamlRoot = XamlRoot,
                Title = "Áp dụng mã khuyến mãi",
                CustomPrimaryButtonText = "Thêm",
                CustomCloseButtonText = "Hủy",
                SelectedVoucher = new VoucherDTO() { VoucherId = Guid.Empty },
            };

            voucherDialog.ButtonOkClick += async (value) =>
            {
                var voucherService = ServicesProvider.GetService<IVoucherService>()!;

                var voucher = value switch
                {
                    VoucherDTO selectedVoucher => selectedVoucher,
                    string code => await voucherService.GetByCode(code),
                    _ => null
                };

                var res = await ValidateVoucher(voucher);
                CurrentOrder.SelectedVoucher = !res ? null : voucher;
            };

            await voucherDialog.ShowAsync();
        }

        private async Task<bool> ValidateVoucher(VoucherDTO? voucher)
        {
            if (voucher == null || voucher.VoucherId == Guid.Empty)
            {
                ShowError("Mã khuyến mãi không tồn tại");
                return false;
            }

            var now = DateTime.Now;
            if (voucher.StartDate > now)
            {
                ShowError("Mã khuyến mãi chưa bắt đầu");
                return false;
            }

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

        private void IncreaseButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem == null)
                return;
            var selectedProduct = (DetailedOrderViewModel)ProductsDataGrid.SelectedItem;
            var selectedProductDto = AvailableProducts
                .FirstOrDefault(x => x.ProductId == selectedProduct.ProductId);
            var valid = selectedProductDto!.ProductIngredientInstances
                !.All(x => x.Item1.Quantity > x.Item2 * (selectedProduct.Quantity + 1));
            if (!valid)
                return;
            selectedProduct.Quantity++;
        }

        private void DecreaseButton_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsDataGrid.SelectedItem == null)
                return;
            var selectedProduct = (DetailedOrderViewModel)ProductsDataGrid.SelectedItem;
            if (selectedProduct.Quantity > 1)
            {
                selectedProduct.Quantity--;
            }
        }
    }
}

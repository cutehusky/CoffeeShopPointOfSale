using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Views.Components;
using CoffeeShopPointOfSale.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using CommunityToolkit.WinUI.UI.Controls;
using CoffeeShopPointOfSale.Services.Interfaces;
using System.Threading.Tasks;
using DTO;

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class OrderManagementPage : Page, IPaginationPage
    {
        private int _lastSelectedIndex = -2;
        public OrderCollectionViewModel OrdersViewModel { get; set; } = new();

        public OrderManagementPage()
        {
            this.InitializeComponent();
            PagingBar.PagingInfo.PageSize = 10;
        }

        public async Task Load(int offset, int limit)
        {
            var orderService = ServicesProvider.GetService<IOrderService>()!;
            var (orders, count) = await orderService.GetAll(offset, limit, (int) _filter);
            OrdersViewModel.Clear();
            OrdersViewModel.Add(orders);

            PagingBar.PagingInfo.TotalItems = count;

            if (_lastSelectedIndex < -1)
                return;
            if (_lastSelectedIndex == -1)
                OrdersDataGrid.SelectedIndex = OrdersViewModel.Orders.Count - 1;
            else if (_lastSelectedIndex < OrdersViewModel.Orders.Count)
                OrdersDataGrid.SelectedIndex = _lastSelectedIndex;
            else
                OrdersDataGrid.SelectedIndex = OrdersViewModel.Orders.Count - 1;
            _lastSelectedIndex = -2;
        }

        private OrderStatusFilter _filter = OrderStatusFilter.All;
        private void OrderFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                _filter = (OrderStatusFilter)comboBox.SelectedIndex;
                if (PagingBar != null && PagingBar.PagingInfo != null)
                    PagingBar.PagingInfo.ForceSetPage(1);
            }
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OrderDialog
            {
                Title = "Thêm đơn hàng",
                XamlRoot = XamlRoot,
                Order = new OrderViewModel(),
                CustomCloseButtonText = "Hủy",
                CustomPrimaryButtonText = "Thêm"
            };

            dialog.ButtonOkClick += ButtonAddDialog_OnClick;
            await dialog.ShowAsync();
        }

        private async void ButtonAddDialog_OnClick(object value)
        {
            var orderService = ServicesProvider.GetService<IOrderService>()!;
            var orderVm = (OrderViewModel)value;
            var orderDto = orderVm.ToDTO();

            if (!await orderService.Add(orderDto))
            {
                // TODO: show error message
            }
            else
            {
                _lastSelectedIndex = 0;
                PagingBar.PagingInfo.ForceSetPage(1);
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem == null)
                return;

            var orderService = ServicesProvider.GetService<IOrderService>()!;
            var order = (OrderViewModel)OrdersDataGrid.SelectedItem;
            var orderId = order.OrderId;
            var res = await orderService.DeleteById(orderId);

            if (!res)
            {
                // TODO: show error message
                _lastSelectedIndex = OrdersDataGrid.SelectedIndex;
                PagingBar.PagingInfo.ForceRefresh();
            }
            else
            {
                if (OrdersDataGrid.SelectedIndex == 0)
                    _lastSelectedIndex = -1;
                else
                    _lastSelectedIndex = OrdersDataGrid.SelectedIndex;
                PagingBar.PagingInfo.ForceRefresh();
            }
        }

        private void ViewDetailButton_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem is OrderViewModel order)
            {
                Frame.Navigate(typeof(DetailedOrderPage), order);
            }
        }

        private void OrderDataGrid_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is DataGrid dataGrid)
            {
                var selectedItem = dataGrid.SelectedItem;
                if (selectedItem != null)
                {
                    DelButton.IsEnabled = true;
                    ViewDetailButton.IsEnabled = true;
                }
                else
                {
                    DelButton.IsEnabled = false;
                    ViewDetailButton.IsEnabled = false;
                }
            }
        }

        private Task PagingBar_OnPageChanged(int offset, int limit)
        {
            return Load((PagingBar.PagingInfo.CurrentPage - 1) *
                       PagingBar.PagingInfo.PageSize, PagingBar.PagingInfo.PageSize);
        }

        public int GetPageNumber()
        {
            return PagingBar.PagingInfo.CurrentPage;
        }

        private async void UpdateButton_ClickAsync(object sender, RoutedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem == null)
                return;


            var dialog = new OrderDialog
            {
                Title = "Thêm đơn hàng",
                XamlRoot = XamlRoot,
                Order = (OrderViewModel)OrdersDataGrid.SelectedItem,
                CustomCloseButtonText = "Hủy",
                CustomPrimaryButtonText = "Cập nhật"
            };

            dialog.ButtonOkClick += ButtonUpdateDialog_OnClick;
            await dialog.ShowAsync();
        }

        private async void ButtonUpdateDialog_OnClick(object value)
        {
            var orderService = ServicesProvider.GetService<IOrderService>()!;
            var orderVm = (OrderViewModel)value;
            var orderDto = orderVm.ToDTO();

            if (!await orderService.Update(orderDto))
            {
                // TODO: show error message
            }
            else
            {
                _lastSelectedIndex = 0;
                PagingBar.PagingInfo.ForceSetPage(1);
            }
        }


    }
}

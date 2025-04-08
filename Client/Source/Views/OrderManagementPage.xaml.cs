using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.ViewModels;
using CoffeeShopPointOfSale.Views.Components;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class OrderManagementPage : Page
    {
        public OrderCollectionViewModel OrdersViewModel { get; set; } = new();

        public OrderManagementPage()
        {
            this.InitializeComponent();
        }

        protected override void OnNavigatedTo(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            _ = Load();
        }

        public async Task Load()
        {
            OrdersViewModel.Clear();
            var orderService = ServicesProvider.GetService<IOrderService>()!;
            var orders = await orderService.GetAll(0, 0);
            OrdersViewModel.Add(orders.Item1);
        }

        private void OrderFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string selectedStatus = (OrderFilterComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "All";

            if (selectedStatus != "All")
            {
                // TODO: implement filtering logic
            }
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OrderDialog
            {
                Title = "Thêm hóa đơn",
                XamlRoot = this.XamlRoot,
                // Create a new OrderViewModel and initialize fields:
                Order = new OrderViewModel
                {
                    CustomerName = string.Empty,
                    CustomerTable = string.Empty,
                    // Pre-populate created at and status
                    OrderCreatedAt = DateTime.UtcNow,
                    OrderStatus = "Pending"
                },
                CustomCloseButtonText = "Cancel",
                CustomPrimaryButtonText = "Thêm"
            };

            // Subscribe to the OK click event.
            dialog.ButtonOkClick += async (value) =>
            {
                var orderService = ServicesProvider.GetService<IOrderService>()!;
                var orderVm = (OrderViewModel)value;

                // Create an OrderDTO from the view model values.
                var orderDto = new DTO.OrderDTO()
                {
                    CustomerName = orderVm.CustomerName,
                    CustomerTable = orderVm.CustomerTable,
                    CreatedAt = orderVm.OrderCreatedAt, // Fix: Use DateTime directly
                    Status = orderVm.OrderStatus == "Pending" ? DTO.OrderStatus.Pending : throw new Exception("Invalid order status"),
                };

                if (await orderService.Add(orderDto))
                {
                    // Add the new order to the list.
                    OrdersViewModel.Add(orderDto);
                    // Navigate to details page if desired.
                    Frame.Navigate(typeof(DetailedOrderPage), orderDto.OrderId);
                }
                else
                {
                    // TODO: show an error message in case of failure.
                }
            };

            await dialog.ShowAsync();
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem == null)
                return;

            var orderService = ServicesProvider.GetService<IOrderService>()!;
            var order = (OrderViewModel)OrdersDataGrid.SelectedItem;
            var idx = OrdersDataGrid.SelectedIndex;
            var orderId = order.OrderId;
            var res = await orderService.DeleteById(orderId);

            if (res)
            {
                OrdersViewModel.RemoveAt(idx);
            }
            else
            {
                // TODO: show error message
            }
        }

        private void ViewDetailButton_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem is OrderViewModel order)
            {
                Frame.Navigate(typeof(DetailedOrderPage), order.OrderId);
            }
        }

        private void OrderDataGrid_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem != null)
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
}

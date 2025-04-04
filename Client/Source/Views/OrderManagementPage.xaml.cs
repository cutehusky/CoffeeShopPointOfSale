using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.MockServices;
using CoffeeShopPointOfSale.ViewModels;
using Microsoft.UI.Xaml.Controls;
using System.Threading.Tasks;
using Microsoft.UI.Xaml.Navigation;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;
using System;

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class OrderManagementPage : Page
    {
        public OrderCollectionViewModel OrdersViewModel { get; set; } = new();
        public OrderManagementPage()
        {
            this.InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            _ = Load();
        }

        public async Task Load()
        {
            OrdersViewModel.Clear();
            var orderService = ServicesProvider.GetService<IOrderService>()!;
            (var orders, _) = await orderService.GetAll(0, 0);
            OrdersViewModel.Add(orders);
        }

        private void OrderFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string selectedStatus = (OrderFilterComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "All";

            if (selectedStatus != "All")
            {
                
            }
        }

        private async void AddButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            CustomerNameTextBox.Text = "";
            CustomerTableTextBox.Text = "";
            OrderCreatedAtTextBlock.Text = DateTime.UtcNow.ToString("dd/MM/yyyy HH:mm:ss");
            OrderStatusTextBlock.Text = "Pending";
            await AddDialog.ShowAsync();
        }
        private async void ButtonAdd_OnClick(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            var orderService = ServicesProvider.GetService<IOrderService>()!;
            var orderDto = new OrderDTO()
            {
                CustomerName = CustomerNameTextBox.Text,
                CustomerTable = CustomerTableTextBox.Text,
                CreatedAt = DateTime.SpecifyKind(DateTime.ParseExact(OrderCreatedAtTextBlock.Text, "dd/MM/yyyy HH:mm:ss", null), DateTimeKind.Utc),
                Status = OrderStatusTextBlock.Text == "Pending" ? OrderStatus.Pending : throw new Exception("Invalid order status"),
            };

            if (await orderService.Add(orderDto))
            {
                OrdersViewModel.Add(orderDto);
                AddDialog.Hide();
                //Frame.Navigate(typeof(DetailedOrderPage), orderDto.OrderId);
            }
        }

        private void ButtonAddDialogCancel_OnClick(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            AddDialog.Hide();
        }

        private async void DeleteButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem == null)
            {
                return;
            }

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

        private void ViewDetailButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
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

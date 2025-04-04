using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.Services.MockServices;
using CoffeeShopPointOfSale.ViewModels;
using DTO;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class ImportExportOrderManagementPage : Page
    {
        public OrderCollectionViewModel OrdersViewModel { get; set; } = new();
        public ImportExportOrderManagementPage()
        {
            this.InitializeComponent();
            _ = Load();
        }

        public async Task Load()
        {
            var orderService = ServicesProvider.GetService<IOrderService>()!;
            var orders = await orderService.GetAll(0, 0);
            OrdersViewModel.Add(orders);
        }
        private void OrderFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string selectedStatus = (OrderFilterComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "1 month";

            if (selectedStatus != "1 month")
            {

            }
        }

        private async void AddButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            IEOrderCreatedAtTextBlock.Text = DateTime.UtcNow.ToString("dd/MM/yyyy HH:mm:ss");
            IEOrderStatusTextBlock.Text = "Completed";
            await AddDialog.ShowAsync();
        }

        private void DeleteButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {

        }

        private void ViewDetailButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {

        }

        private void OrderDataGrid_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IEOrdersDataGrid.SelectedItem != null)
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

        private async void ButtonAddDialogOK_OnClick(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            var orderService = ServicesProvider.GetService<IOrderService>()!;
            var orderDto = new OrderDTO()
            {
                CreatedAt = DateTime.SpecifyKind(DateTime.ParseExact(IEOrderCreatedAtTextBlock.Text, "dd/MM/yyyy HH:mm:ss", null), DateTimeKind.Utc),
                Status = IEOrderStatusTextBlock.Text == "Completed" ? OrderStatus.Completed : throw new Exception("Invalid order status"),
            };

            if (await orderService.Add(orderDto))
            {
                OrdersViewModel.Add(orderDto);
                AddDialog.Hide();
                Frame.Navigate(typeof(DetailedOrderPage), orderDto.OrderId);
            }
        }

        private void ButtonAddDialogCancel_OnClick(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            AddDialog.Hide();
        }

        private void DetailedOrderComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}

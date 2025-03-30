using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.MockServices;
using CoffeeShopPointOfSale.Views;
using CoffeeShopPointOfSale.ViewModels;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Threading.Tasks;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class ImportExportOrderManagementPage : Page
    {
        public FullObservableCollection<OrderViewModel> Orders { get; } = new FullObservableCollection<OrderViewModel>();
        public ImportExportOrderManagementPage()
        {
            this.InitializeComponent();
            _ = Load();
        }

        public async Task Load()
        {
            ServicesProvider.AddSingletonService<MockOrderService>();
            var orderService = ServicesProvider.GetService<MockOrderService>()!;
            var result = await orderService.GetAll(0, 0);
            foreach (var orderDto in result)
            {
                Orders.Add(new OrderViewModel()
                {
                    OrderId = orderDto.OrderId,
                    OrderCreatedAt = orderDto.CreatedAt ?? DateTime.Now,
                    OrderPrice = orderDto.TotalPrice.ToString() ?? "0",
                });
            }
        }
        private void OrderFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string selectedStatus = (OrderFilterComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "1 month";

            if (selectedStatus != "1 month")
            {

            }
        }

        private void AddNewOrderButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            Frame.Navigate(typeof(DetailedOrderPage));
        }

        private void ListViewOrders_ItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is OrderViewModel order)
            {
                Frame.Navigate(typeof(DetailedOrderPage), order.OrderId);
            }
        }
    }
}

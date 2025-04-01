using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.MockServices;
using CoffeeShopPointOfSale.ViewModels;
using Microsoft.UI.Xaml.Controls;
using System.Threading.Tasks;
using Microsoft.UI.Xaml.Navigation;
using CoffeeShopPointOfSale.Services.Interfaces;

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
            //ServicesProvider.AddSingletonService<MockOrderService>();
            var orderService = ServicesProvider.GetService<IOrderService>()!;
            var orders = await orderService.GetAll(0, 0);
            OrdersViewModel.Add(orders);
        }

        private void OrderFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string selectedStatus = (OrderFilterComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "All";

            if (selectedStatus != "All")
            {
                
            }
        }

        private void AddNewOrderButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            Frame.Navigate(typeof(DetailedOrderPage));
        }

        private void EditOrder_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {

        }

        private void DeleteOrder_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {

        }

        private void CompleteOrder_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {

        }
    }
}

using Microsoft.UI.Xaml.Controls;
using CoffeeShopPointOfSale.ViewModels;
using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.Services.MockServices;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class DetailedOrderPage : Page
    {
        private Guid _orderId;
        public ObservableCollection<ProductViewModel> Products { get; } = new ObservableCollection<ProductViewModel>();

        public DetailedOrderPage()
        {
            this.InitializeComponent();
            _ = Load();
        }

        protected override void OnNavigatedTo(Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);

            if (e.Parameter is Guid orderId)
            {
                this._orderId = orderId;
            }
        }

        public async Task Load()
        {
            var orderService = ServicesProvider.GetService<MockOrderService>()!;
            var order = await orderService.GetById(this._orderId);
            var products = order.OrderDetails;

            foreach (var product in products)
            {
                var productViewModel = new ProductViewModel
                {
                    Name = product.Product.Name,
                    Price = product.Price.ToString(),
                    Quantity = product.Quantity,
                    TotalPrice = (product.Price * product.Quantity * 1.1).ToString()
                };
                this.Products.Add(productViewModel);
            }
        }
    }
}

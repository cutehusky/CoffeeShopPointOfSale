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

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class DetailedOrderPage : Page
    {
        private Guid _orderId { get; set; }
        private int _currentProductIndex { get; set; } = -1;
        private List<ProductDTO> _products { get; set; } = new();

        public OrderViewModel CurrentOrder { get; set; } = new();
        public ObservableCollection<DetailedOrderViewModel> Products { get; } = new ObservableCollection<DetailedOrderViewModel>();

        private float _tax { get; set; } = 1.1f;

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
            var order = await orderService.GetById(this._orderId);
            var products = order.OrderDetails;

            if (order != null)
            {
                CurrentOrder.OrderId = order.OrderId;
                CurrentOrder.OrderStatus = order.Status.ToString() ?? OrderStatus.Pending.ToString();
                CurrentOrder.OrderCreatedAt = order.CreatedAt ?? new DateTime();
                CurrentOrder.OrderPrice = order.TotalPrice.ToString() ?? "0";
                CurrentOrder.CustomerName = order.CustomerName ?? "";
                CurrentOrder.CustomerTable = order.CustomerTable ?? "";
                CurrentOrder.OrderPriceBeforeTax = (order.TotalPrice / this._tax).ToString() ?? "0";
            }

            foreach (var product in products)
            {
                var productViewModel = new DetailedOrderViewModel
                {
                    Name = product.Product.Name,
                    Price = product.Price.ToString(),
                    Quantity = product.Quantity,
                    TotalPrice = (product.Price * product.Quantity * 1.1).ToString()
                };
                this.Products.Add(productViewModel);
            }

            var productService = ServicesProvider.GetService<IProductService>()!;
            this._products = (await productService.GetAll(0, 0)).Item1;
        }

        private void ProductComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProductComboBox.SelectedItem is string selectedProduct)
            {
                var product = this._products.FirstOrDefault(p => p.Name == selectedProduct);
                if (product != null)
                {
                    _currentProductIndex = this._products.IndexOf(product);
                    ProductTextBox.Text = product.Name;
                    ProductPriceTextBox.Text = product.Price.ToString();
                }
            }
        }

        private async void ButtonAddDialog_OnClick(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            var orderService = ServicesProvider.GetService<IOrderService>()!;
            var oldOrder = await orderService.GetById(this._orderId);
            var orderDto = new OrderDTO()
            {
                OrderId = CurrentOrder.OrderId,
                CustomerName = CurrentOrder.CustomerName,
                CustomerTable = CurrentOrder.CustomerTable,
                CreatedAt = CurrentOrder.OrderCreatedAt,
                Status = Enum.Parse<OrderStatus>(CurrentOrder.OrderStatus),
                TotalPrice = (oldOrder.TotalPrice + float.Parse(CurrentOrder.OrderPrice)) ?? 0f,
                OrderDetails = new List<OrderDetailDTO>()
                {
                    new OrderDetailDTO()
                    {
                        ProductId = this._products[_currentProductIndex].ProductId,
                        Price = this._products[_currentProductIndex].Price ?? 0,
                        Quantity = int.Parse(ProductNumberTextBox.Text) <= 0 ? 1 : int.Parse(ProductNumberTextBox.Text),
                        Product = this._products[_currentProductIndex],
                    }
                }
            };

            if (oldOrder != null && oldOrder.OrderDetails.Count > 0)
            {
                foreach (var detail in oldOrder.OrderDetails)
                {
                    orderDto.OrderDetails.Add(detail);
                }
            }

            UpdatePriceOfOrder(orderDto);

            if (await orderService.Update(orderDto))
            {
                var product = orderDto.OrderDetails.ElementAt(0);
                var detailedOrder = new DetailedOrderViewModel
                {
                    Name = product.Product.Name,
                    Price = product.Price.ToString(),
                    Quantity = product.Quantity,
                    TotalPrice = (product.Price * product.Quantity * 1.1).ToString()
                };
                Products.Add(detailedOrder);
            }
            else
            {
                // TODO: show error message
            }

            AddDialog.Hide();
        }

        private void ButtonAddDialogCancel_OnClick(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            AddDialog.Hide();
        }

        private void UpdateProductButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {

        }

        private void ChangeProductQuantity_ValueChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
        {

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

        private async void AddButton_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
        {
            ProductTextBox.Text = "";
            ProductNumberTextBox.Text = "1";
            ProductPriceTextBox.Text = "";
            ProductComboBox.ItemsSource = this._products.Select(p => p.Name);
            await AddDialog.ShowAsync();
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

        private void UpdatePriceOfOrder(OrderDTO orderDto)
        {
            var originalPrice = orderDto.OrderDetails.Sum(p => p.Price * p.Quantity);
            orderDto.TotalPrice = originalPrice * this._tax;

            CurrentOrder.OrderPriceBeforeTax = originalPrice.ToString();
            CurrentOrder.OrderPrice = orderDto.TotalPrice.ToString();
        }
    }
}

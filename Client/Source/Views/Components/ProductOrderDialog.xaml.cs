using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.ViewModels;
using DTO;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace CoffeeShopPointOfSale.Views.Components
{
    public sealed partial class ProductOrderDialog : CustomContentDialog
    {
        public ObservableCollection<ProductDTO> AvailableProducts { get; private set; } = new();
        public int Quantity { get; private set; } = 1;

        public DetailedOrderViewModel SelectedProduct
        {
            get => (DetailedOrderViewModel)FormValue;
            set => FormValue = value;
        }

        public ProductOrderDialog()
        {
            InitializeComponent();
            LoadProducts();
        }

        private async void LoadProducts()
        {
            var productService = ServicesProvider.GetService<IProductService>()!;
            var res = await productService.GetAll(0, 0);
            AvailableProducts.Clear();
            foreach (var product in res.Item1)
            {
                AvailableProducts.Add(product);
            }
        }

        private void ProductComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProductComboBox.SelectedItem is ProductDTO product)
            {
                Quantity = 1;
                SelectedProduct.Name = product.Name!;
                SelectedProduct.ProductId = product.ProductId;
                SelectedProduct.Price = product.Price ?? 0;
                SelectedProduct.Quantity = Quantity;
                SelectedProduct.TotalPrice = (SelectedProduct.Price * SelectedProduct.Quantity).ToString();
            }
        }

        private void QuantityTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(QuantityTextBox.Text, out int quantity))
            {
                Quantity = quantity;
                SelectedProduct.Quantity = Quantity;
                SelectedProduct.TotalPrice = (SelectedProduct.Price * SelectedProduct.Quantity).ToString();
            }
            else
            {
                QuantityTextBox.Text = "1";
                Quantity = 1;
                SelectedProduct.Quantity = Quantity;
                SelectedProduct.TotalPrice = (SelectedProduct.Price * SelectedProduct.Quantity).ToString();
            }
        }
    }
}
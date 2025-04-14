using CoffeeShopPointOfSale.ViewModels;
using DTO;
using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;

namespace CoffeeShopPointOfSale.Views.Components
{
    public sealed partial class ProductOrderDialog : CustomContentDialog
    {
        public ObservableCollection<ProductDTO> AvailableProducts { get; set; } = new();
        public int Quantity { get; private set; } = 1;

        public DetailedOrderViewModel SelectedProduct
        {
            get => (DetailedOrderViewModel)FormValue;
            set => FormValue = value;
        }

        public ProductOrderDialog()
        {
            InitializeComponent();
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
            }
        }

        private void QuantityTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(QuantityTextBox.Text, out int quantity))
            {
                Quantity = quantity;
                SelectedProduct.Quantity = Quantity;
            }
            else
            {
                QuantityTextBox.Text = "1";
                Quantity = 1;
                SelectedProduct.Quantity = Quantity;
            }
        }
    }
}
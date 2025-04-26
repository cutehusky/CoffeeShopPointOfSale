using CoffeeShopPointOfSale.ViewModels;
using DTO;
using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;

namespace CoffeeShopPointOfSale.Views.Components
{
    public sealed partial class ProductOrderDialog : CustomContentDialog
    {
        public ObservableCollection<ProductDTO> AvailableProducts { get; set; } = new();
        public int Quantity { get; private set; } = 1;
        private ProductDTO _selectedProductDto;

        public DetailedOrderViewModel SelectedProduct
        {
            get => (DetailedOrderViewModel)FormValue;
            set => FormValue = value;
        }

        public ProductOrderDialog()
        {
            InitializeComponent();
        }

        protected override bool CheckValid()
        {
            if (ProductComboBox.SelectedItem == null)
                return false;
            if (SelectedProduct.Quantity <= 0)
                return false;
            return true;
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
                _selectedProductDto = product;
                QuantityTextBox.IsEnabled = true;
            }
        }

        private void QuantityTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(QuantityTextBox.Text, out int quantity))
            {
                var valid = _selectedProductDto.ProductIngredientInstances
                    !.All(x => x.Item1.Quantity > x.Item2 * quantity);
                if (!valid)
                {
                    Quantity = 1;
                    QuantityTextBox.Text = "1"; // TODO: Calculate Max available here instead of reset to 1 
                    SelectedProduct.Quantity = Quantity;
                    return;
                }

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
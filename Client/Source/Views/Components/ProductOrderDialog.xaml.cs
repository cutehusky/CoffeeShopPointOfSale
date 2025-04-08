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
        public ObservableCollection<ProductDTO> AvailableProducts { get; set; }
        public ProductDTO SelectedProduct { get; private set; }
        public int Quantity { get; private set; } = 1;

        public ProductOrderDialog()
        {
            InitializeComponent();
        }

        private void ButtonOK_OnClick(object sender, RoutedEventArgs e)
        {
            if (ProductComboBox.SelectedItem is ProductDTO product &&
                int.TryParse(QuantityTextBox.Text, out int quantity))
            {
                SelectedProduct = product;
                Quantity = quantity;
                //ButtonOkClick?.Invoke(this);
            }
            Hide();
        }

        private void ButtonCancel_OnClick(object sender, RoutedEventArgs e)
        {
            //ButtonCancelClick?.Invoke(this);
            Hide();
        }
    }
}
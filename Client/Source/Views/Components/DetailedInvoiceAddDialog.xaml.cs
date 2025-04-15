using CoffeeShopPointOfSale.ViewModels;
using DTO;
using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text.RegularExpressions;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CoffeeShopPointOfSale.Views.Components
{
    public sealed partial class DetailedInvoiceDialog : CustomContentDialog
    {
        public ObservableCollection<IngredientDTO> AvailableIngredients { get; set; }
        public DetailedInvoiceViewModel DetailedInvoiceViewModel
        {
            get => (DetailedInvoiceViewModel)FormValue;
            set => FormValue = value;
        }

        public DetailedInvoiceDialog()
        {
            this.InitializeComponent();
        }

        private void InvoicePrice_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!Regex.IsMatch(InvoicePriceTextBox.Text, @"^\d+$"))
            {
                InvoicePriceTextBox.Header = "* Invalid Price *";
                return;
            }
            else
            {
                InvoicePriceTextBox.Header = "";
            }
        }

        private void InvoiceTax_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (!Regex.IsMatch(InvoiceTaxTextBox.Text, @"^\d+(\.\d+)?$"))
            {
                InvoiceTaxTextBox.Header = "* Invalid Tax *";
                return;
            }
            else
            {
                InvoiceTaxTextBox.Header = "";
            }
        }

        private void DetailedInvoiceTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = DetailedInvoiceComboBox.SelectedItem as ComboBoxItem;
            string selectedStatus = selectedItem?.Tag?.ToString() ?? "Ingredient";

            if (selectedStatus == "Ingredient")
            {
                DetailedInvoiceIngredientsComboBox.IsEnabled = true;
                DetailedInvoiceIngredientsComboBox.SelectedItem = null;
                InvoiceTaxTextBox.IsEnabled = true;
                InvoicePriceTextBox.IsEnabled = true;
                InvoiceTextBox.IsEnabled = false;
            }
            else
            {
                DetailedInvoiceIngredientsComboBox.IsEnabled = false;
                DetailedInvoiceIngredientsComboBox.SelectedItem = null;
                InvoiceTaxTextBox.IsEnabled = true;
                InvoicePriceTextBox.IsEnabled = true;
                InvoiceTextBox.IsEnabled = true;
            }
        }

        private void DetailedInvoiceIngredientsComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int selectedIndex = DetailedInvoiceIngredientsComboBox.SelectedIndex;

            if (selectedIndex >= 0 && selectedIndex < AvailableIngredients.Count)
            {
                var selectedIngredient = AvailableIngredients[selectedIndex];
                DetailedInvoiceViewModel.Name = selectedIngredient?.Name ?? "";
            }
            else
            {

            }
        }

    }
}

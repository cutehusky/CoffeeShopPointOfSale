using CoffeeShopPointOfSale.ViewModels;
using DTO;
using Microsoft.UI.Xaml.Controls;
using System.Collections.ObjectModel;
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
            if (int.TryParse(InvoicePriceTextBox.Text, out int price))
            {
                if (price < 0)
                {
                    InvoicePriceTextBox.Text = "0";
                    DetailedInvoiceViewModel.ExpenseAmount = 0;
                    return;
                }
            }
            else
            {
                InvoicePriceTextBox.Text = "0";
                DetailedInvoiceViewModel.ExpenseAmount = 0;
                return;
            }
        }

        private void InvoiceTax_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(InvoiceTaxTextBox.Text, out int tax))
            {
                if (tax < 0)
                {
                    InvoiceTaxTextBox.Text = "0";
                    DetailedInvoiceViewModel.Tax = 0;
                    return;
                }
            }
            else
            {
                InvoiceTaxTextBox.Text = "0";
                DetailedInvoiceViewModel.Tax = 0;
                return;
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
                InvoiceTextBox.IsEnabled = false;
            }
            else
            {
                DetailedInvoiceIngredientsComboBox.IsEnabled = false;
                DetailedInvoiceIngredientsComboBox.SelectedItem = null;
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

        override protected bool CheckValid()
        {
            if (DetailedInvoiceViewModel.Name.Length == 0 || DetailedInvoiceViewModel.Name.Trim().Length == 0)
                return false;
            if (DetailedInvoiceViewModel.ExpenseAmount < 0)
                return false;
            if (DetailedInvoiceViewModel.Tax < 0)
                return false;
            if (DetailedInvoiceViewModel.Quantity <= 0)
                return false;
            return true;
        }

    }
}

using CoffeeShopPointOfSale.ViewModels;
using Microsoft.UI.Xaml.Controls;
using System.Text.RegularExpressions;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CoffeeShopPointOfSale.Views.Components
{
    public sealed partial class DetailedInvoiceDialog : CustomContentDialog
    {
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
    }
}

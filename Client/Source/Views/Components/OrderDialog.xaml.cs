using Microsoft.UI.Xaml.Controls;
using CoffeeShopPointOfSale.ViewModels;
using System.Text.RegularExpressions;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CoffeeShopPointOfSale.Views.Components
{
    public sealed partial class OrderDialog : CustomContentDialog
    {
        public OrderViewModel Order
        {
            get => (OrderViewModel)FormValue;
            set => FormValue = value;
        }

        public OrderDialog()
        {
            this.InitializeComponent();
        }

        protected override bool CheckValid()
        {
            if (Order.CustomerName.Length == 0 || Order.CustomerName.Trim().Length == 0)
                return false;
            if (Order.CustomerTable.Length == 0 || Order.CustomerTable.Trim().Length == 0)
                return false;
            if (!Regex.IsMatch(Order.CustomerTable, @"^\d+$"))
                return false;
            return true;
        }

        private void CutomerTable_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (int.TryParse(CustomerTableTextBox.Text, out int tableNumber))
            {
                if (tableNumber <= 0)
                {
                    CustomerTableTextBox.Text = "1";
                    tableNumber = 1;
                }
                Order.CustomerTable = tableNumber.ToString();
            } 
            else
            {
                CustomerTableTextBox.Text = "1";
                Order.CustomerTable = "1";
            }
        }
    }
}

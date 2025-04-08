using CoffeeShopPointOfSale.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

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

        private void ButtonOK_OnClick(object sender, RoutedEventArgs e)
        {
            // You can add any validation logic here before closing the dialog.
            Hide();
            // Raise an event or call a callback from the parent if needed.
            ButtonOkClick?.Invoke(Order);
        }

        private void ButtonCancel_OnClick(object sender, RoutedEventArgs e)
        {
            Hide();
        }

        // An event for when the OK button is clicked.
        public event System.Action<object> ButtonOkClick;
    }
}

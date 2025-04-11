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

    }
}

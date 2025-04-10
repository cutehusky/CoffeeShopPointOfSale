using CoffeeShopPointOfSale.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace CoffeeShopPointOfSale.Views.Components
{
    public sealed partial class ProductDetailsDialog : CustomContentDialog
    {
        public ProductViewModel Product { get; set; }

        public ProductDetailsDialog()
        {
            this.InitializeComponent();
        }

        public void InitializeLists()
        {
            IngredientsList.ItemsSource = Product?.ProductIngredientInstances;
            DevicesList.ItemsSource = Product?.ProductDeviceInstances;
        }
    }
}

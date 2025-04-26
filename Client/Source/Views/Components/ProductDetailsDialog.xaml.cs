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

        protected override bool CheckValid()
        {
            if (Product.Name.Length == 0 || Product.Name.Trim().Length == 0)
                return false;
            return true;
        }

    }
}

using CoffeeShopPointOfSale.ViewModels;
using CoffeeShopPointOfSale.Views.Components;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CoffeeShopPointOfSale.Views.Components
{
    public sealed partial class InvoiceDialog : CustomContentDialog
    {
        public InvoiceViewModel Order
        {
            get => (InvoiceViewModel)FormValue;
            set => FormValue = value;
        }

        public InvoiceDialog()
        {
            this.InitializeComponent();
        }

        protected override bool CheckValid()
        {
            if (Order.Name.Length == 0 || Order.Name.Trim().Length == 0)
                return false;
            return true;
        }
    }
}

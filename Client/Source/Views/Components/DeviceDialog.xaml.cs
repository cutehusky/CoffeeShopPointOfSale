using CoffeeShopPointOfSale.ViewModels;
using DTO;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CoffeeShopPointOfSale.Views.Components
{
    public sealed partial class DeviceDialog : CustomContentDialog
    {
        public DeviceViewModel Device
        {
            get => (DeviceViewModel) FormValue;
            set => FormValue = value;
        }
        
        public DeviceDialog()
        {
            this.InitializeComponent();
        }
    }
}

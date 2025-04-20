using CoffeeShopPointOfSale.ViewModels;
using Microsoft.UI.Xaml.Controls;
using CoffeeShopPointOfSale.ViewModels;

namespace CoffeeShopPointOfSale.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class RevenueReportPage : Page
    {
        public RevenueReportViewModel ViewModel { get; } = new RevenueReportViewModel();
        public RevenueReportPage()
        {
            this.InitializeComponent();
        }
    }
}

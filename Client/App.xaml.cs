using System;
using System.Net.Http;
using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.Services.MockServices;
using CoffeeShopPointOfSale.Services.RestServices;
using CoffeeShopPointOfSale.Views;
using Microsoft.UI.Xaml;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CoffeeShopPointOfSale
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        private const string ServerBaseUri = "http://localhost:5057/api/";
        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            InitializeComponent();
            SetupRestService();
            //SetupMockService();
        }

        private void SetupMockService()
        {
            ServicesProvider.AddSingletonService<IDeviceService>(
                new MockDeviceService());
            ServicesProvider.AddSingletonService<IIngredientService>(
                new MockIngredientService());
            ServicesProvider.AddSingletonService<IInvoiceService>(
                new MockInvoiceService());
            ServicesProvider.AddSingletonService<IOrderService>(
                new MockOrderService());
            ServicesProvider.AddSingletonService<IProductService>(
                new MockProductService());
            ServicesProvider.AddSingletonService<ISalesPromotionService>(
                new MockSalesPromotionService());
            ServicesProvider.AddSingletonService<IVoucherService>(
                new MockVoucherService());
        }

        private void SetupRestService()
        {
            ServicesProvider.AddSingletonService<IDeviceService>(
                new RestDeviceService(
                    new HttpClient {BaseAddress = new Uri(ServerBaseUri)}));
            ServicesProvider.AddSingletonService<IIngredientService>(
                new RestIngredientService(
                    new HttpClient {BaseAddress = new Uri(ServerBaseUri)}));
            ServicesProvider.AddSingletonService<IInvoiceService>(
                new RestInvoiceService(
                    new HttpClient {BaseAddress = new Uri(ServerBaseUri)}));
            ServicesProvider.AddSingletonService<IOrderService>(
                new RestOrderService(
                    new HttpClient {BaseAddress = new Uri(ServerBaseUri)}));
            ServicesProvider.AddSingletonService<IProductService>(
                new RestProductService(
                    new HttpClient {BaseAddress = new Uri(ServerBaseUri)}));
            ServicesProvider.AddSingletonService<ISalesPromotionService>(
                new RestSalesPromotionService(
                    new HttpClient {BaseAddress = new Uri(ServerBaseUri)}));
            ServicesProvider.AddSingletonService<IVoucherService>(
                new RestVoucherService(
                    new HttpClient {BaseAddress = new Uri(ServerBaseUri)}));
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            m_window = new MainWindow();
            m_window.Activate();
        }

        private Window? m_window;
    }
}

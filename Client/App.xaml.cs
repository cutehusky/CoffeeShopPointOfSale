using System;
using System.Net.Http;
using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.Services.MockServices;
using CoffeeShopPointOfSale.Services.RestServices;
using CoffeeShopPointOfSale.Views;
using Microsoft.UI.Xaml;

namespace CoffeeShopPointOfSale
{
    public partial class App : Application
    {
        private const string ServerBaseUri = "http://localhost:5057/";
        private static readonly HttpClient HttpClient = new() { BaseAddress = new Uri(ServerBaseUri) };

        public App()
        {
            InitializeComponent();
            SetupRestService();
            SetupMockService();
        }

        private void SetupMockService()
        {
            ServicesProvider.AddSingletonService<IDeviceService>(new MockDeviceService());
            ServicesProvider.AddSingletonService<IIngredientService>(new MockIngredientService());
            ServicesProvider.AddSingletonService<IInvoiceService>(new MockInvoiceService());
            ServicesProvider.AddSingletonService<IOrderService>(new MockOrderService());
            ServicesProvider.AddSingletonService<IProductService>(new MockProductService());
            ServicesProvider.AddSingletonService<ISalesPromotionService>(new MockSalesPromotionService());
            ServicesProvider.AddSingletonService<IVoucherService>(new MockVoucherService());
        }

        private void SetupRestService()
        {
            ServicesProvider.AddSingletonService<IDeviceService>(new RestDeviceService(HttpClient));
            ServicesProvider.AddSingletonService<IIngredientService>(new RestIngredientService(HttpClient));
            ServicesProvider.AddSingletonService<IInvoiceService>(new RestInvoiceService(HttpClient));
            ServicesProvider.AddSingletonService<IOrderService>(new RestOrderService(HttpClient));
            ServicesProvider.AddSingletonService<IProductService>(new RestProductService(HttpClient));
            ServicesProvider.AddSingletonService<ISalesPromotionService>(new RestSalesPromotionService(HttpClient));
            ServicesProvider.AddSingletonService<IVoucherService>(new RestVoucherService(HttpClient));
            ServicesProvider.AddSingletonService<ILLMService>(new RestLLMService(HttpClient));
        }

        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            MWindow = new MainWindow();
            MWindow.Activate();
        }

        public MainWindow? MWindow { get; set; }
    }
}

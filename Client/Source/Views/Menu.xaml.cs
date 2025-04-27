using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.ViewModels;
using CoffeeShopPointOfSale.Services.Interfaces;
using DTO;
using System.Threading.Tasks;

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class Menu : Page
    {
        public ProductCollectionViewModel ProductViewModel { get; set; } = new();

        public Menu()
        {
            this.InitializeComponent();
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            await LoadProducts();
        }

        private async Task LoadProducts()
        {
            var productService = ServicesProvider.GetService<IProductService>()!;
            var res = await productService.GetAll(0, 0, (int)ProductStatusFilter.All);
            ProductViewModel.Clear();

            foreach (var productDto in res.Item1)
            {
                var previewImage = await productService.GetFileAsync(productDto.ImageUrl ?? "");
                ProductViewModel.Add(productDto, previewImage);
            }
        }
    }
}
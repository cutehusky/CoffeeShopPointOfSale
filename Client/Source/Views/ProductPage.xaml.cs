using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using DTO;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.ViewModels;
using CommunityToolkit.WinUI.UI.Controls;
using CoffeeShopPointOfSale.Views.Components;

namespace CoffeeShopPointOfSale.Views
{
    public sealed partial class ProductPage : Page
    {
        // The collection of products displayed on the page.
        public ProductCollectionViewModel ProductViewModel { get; set; }

        // Collection of available ingredients loaded from the database.
        private ObservableCollection<IngredientDTO> _availableIngredients = new();

        // Collection of available devices loaded from the database.
        private ObservableCollection<DeviceDTO> _availableDevices = new();

        // Collection to track the ingredients selected for the new product.
        public ObservableCollection<IngredientSelectionViewModel> SelectedIngredients { get; set; } = new();

        // Collection to track the devices selected for the new product.
        public ObservableCollection<DeviceSelectionViewModel> SelectedDevices { get; set; } = new();

        public ProductPage()
        {
            this.InitializeComponent();
            PagingBar.PagingInfo.PageSize = 20;
            ProductViewModel = new ProductCollectionViewModel(_availableIngredients, _availableDevices);
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            await LoadIngredients();
            await LoadDevices();
            await LoadProducts(0, 20);
        }

        private async Task LoadProducts(int offset, int limit)
        {
            var productService = ServicesProvider.GetService<IProductService>()!;
            var res = await productService.GetAll(offset, limit);
            if (res == null || res.Item1 == null)
            {
                return;
            }
            ProductViewModel.Clear();

            foreach (var productDto in res.Item1)
            {
                ProductViewModel.Add(new ProductViewModel(
                    productDto,
                    _availableIngredients,
                    _availableDevices
                ));
            }

            PagingBar.PagingInfo.TotalItems = res.Item2;
        }

        private async Task LoadIngredients()
        {
            var ingredientService = ServicesProvider.GetService<IIngredientService>()!;
            var ingredients = await ingredientService.GetAll(0, 0);
            _availableIngredients = new ObservableCollection<IngredientDTO>(ingredients.Item1);
        }

        private async Task LoadDevices()
        {
            var deviceService = ServicesProvider.GetService<IDeviceService>()!;
            // Assuming GetAll returns a tuple: (List<DeviceDTO>, int totalItems)
            var devices = await deviceService.GetAll(0, 0);
            _availableDevices = new ObservableCollection<DeviceDTO>(devices.Item1);
        }

        private async void ButtonAddProductDialog_OnClick(object sender, RoutedEventArgs e)
        {
            var dialog = new ProductDialog
            {
                Title = "Thêm sản phẩm",
                XamlRoot = this.XamlRoot,
                AvailableIngredients = new ObservableCollection<IngredientDTO>(_availableIngredients),
                AvailableDevices = new ObservableCollection<DeviceDTO>(_availableDevices),
                CustomCloseButtonText = "Hủy",
                CustomPrimaryButtonText = "Thêm"
            };

            dialog.Closed += async (s, args) =>
            {
                if (dialog.Result == null) return;

                var dto = new ProductDTO
                {
                    Name = dialog.Result.Name,
                    Category = dialog.Result.Category,
                    Price = dialog.Result.Price,
                    EstimatedPrepTime = dialog.Result.EstimatedPrepTime,
                    Description = dialog.Result.Description,
                    ProductIngredients = dialog.Result.SelectedIngredients
                        .Select(si => Tuple.Create(si.IngredientId, si.Amount)).ToList(),
                    ProductDevices = dialog.Result.SelectedDevices
                };

                var productService = ServicesProvider.GetService<IProductService>()!;
                if (await productService.Add(dto))
                {
                    var vm = new ProductViewModel(dto, _availableIngredients, _availableDevices);
                    ProductViewModel.Add(vm);
                }
            };

            await dialog.ShowAsync();
        }



        private async void ButtonEditProductDialog_OnClick(object sender, RoutedEventArgs e)
        {
            if (ProductsListView.SelectedItem == null)
                return;

            var productVM = (ProductViewModel)ProductsListView.SelectedItem;
            var dialog = new ProductDialog
            {
                Title = "Cập nhật sản phẩm",
                XamlRoot = XamlRoot,
                AvailableIngredients = new ObservableCollection<IngredientDTO>(_availableIngredients),
                AvailableDevices = new ObservableCollection<DeviceDTO>(_availableDevices),
                CustomCloseButtonText = "Hủy",
                CustomPrimaryButtonText = "Cập nhật",
                Product = productVM
            };

            dialog.Closed += async (s, args) =>
            {
                if (dialog.Result == null) return;

                var dto = new ProductDTO
                {
                    ProductId = productVM.ProductId,
                    Name = dialog.Result.Name,
                    Category = dialog.Result.Category,
                    Price = dialog.Result.Price,
                    EstimatedPrepTime = dialog.Result.EstimatedPrepTime,
                    Description = dialog.Result.Description,
                    ProductIngredients = dialog.Result.SelectedIngredients
                        .Select(si => Tuple.Create(si.IngredientId, si.Amount)).ToList(),
                    ProductDevices = dialog.Result.SelectedDevices
                };

                var productService = ServicesProvider.GetService<IProductService>()!;
                if (await productService.Update(dto))
                {
                    var vm = new ProductViewModel(dto, _availableIngredients, _availableDevices);
                    int idx = ProductViewModel.Products.IndexOf(productVM);
                    ProductViewModel.Update(idx, vm.ToDTO());
                    PagingBar.PagingInfo.ForceRefresh();
                }
                else
                {
                    // TODO: show error
                }
            };

            await dialog.ShowAsync();
        }



        private async void ButtonDeleteProduct_OnClick(object sender, RoutedEventArgs e)
        {
            if (ProductsListView.SelectedItem == null)
                return;

            var productService = ServicesProvider.GetService<IProductService>()!;
            var product = (ProductViewModel)ProductsListView.SelectedItem;
            int idx = ProductsListView.SelectedIndex;
            bool res = await productService.DeleteById(product.ProductId);
            if (res)
            {
                ProductViewModel.RemoveAt(idx);
            }
            else
            {
                // TODO: Display error message.
            }
        }
        private void ProductsListView_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is DataGrid listView)
            {
                var selectedItem = listView.SelectedItem;
                EditProductButton.IsEnabled = selectedItem != null;
                DelProductButton.IsEnabled = selectedItem != null;
            }
        }


        private Task PagingBar_OnPageChanged(int offset, int limit)
        {
            return LoadProducts((PagingBar.PagingInfo.CurrentPage - 1) * PagingBar.PagingInfo.PageSize, PagingBar.PagingInfo.PageSize);
        }
    }

}

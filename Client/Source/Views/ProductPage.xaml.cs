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
            // Bind the selected ingredients and devices list controls to our ObservableCollections.
            ProductViewModel = new ProductCollectionViewModel(_availableIngredients, _availableDevices);
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);


            // Load dependencies first
            await LoadIngredients();
            await LoadDevices();


            // Now load products
            await LoadProducts(0, 20);
        }

        // Loads products from the product service.
        private async Task LoadProducts(int offset, int limit)
        {
            //ProductViewModel.Clear();
            var productService = ServicesProvider.GetService<IProductService>()!;

            // Get products from service
            var res = await productService.GetAll(offset, limit);

            // Add null check for service response
            if (res == null || res.Item1 == null)
            {
                // Handle error (log/show message)
                return;
            }

            // Clear existing products
            ProductViewModel.Clear();

            // Add new products
            foreach (var productDto in res.Item1)
            {
                ProductViewModel.Add(new ProductViewModel(
                    productDto,
                    _availableIngredients,
                    _availableDevices
                ));
            }

            // Update pagination
            PagingBar.PagingInfo.TotalItems = res.Item2;
        }

        // Loads available ingredients from the ingredient service and binds them to the ComboBox.
        private async Task LoadIngredients()
        {
            var ingredientService = ServicesProvider.GetService<IIngredientService>()!;
            var ingredients = await ingredientService.GetAll(0, 0);
            _availableIngredients = new ObservableCollection<IngredientDTO>(ingredients.Item1);
        }

        // Loads available devices from the device service and binds them to the ComboBox.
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
                    // Create the ViewModel with required dependencies
                    var vm = new ProductViewModel(dto, _availableIngredients, _availableDevices);

                    // Add the ViewModel directly using the new overload
                    ProductViewModel.Add(vm);
                }
            };

            await dialog.ShowAsync();
        }



        private async void ButtonEditProductDialog_OnClick(object sender, RoutedEventArgs e)
        {
            if (ProductsListView.SelectedItem == null)
                return;

            var product = (ProductViewModel)ProductsListView.SelectedItem;

            var dialog = new ProductDialog
            {
                Title = "Cập nhật sản phẩm",
                XamlRoot = this.XamlRoot,
                Product = new ProductDTO
                {
                    ProductId = product.ProductId,
                    Name = product.Name,
                    Category = product.Category,
                    Price = product.Price,
                    EstimatedPrepTime = product.EstimatedPrepTime,
                    Description = product.Description,
                    ProductIngredients = product.ProductIngredients,
                    ProductDevices = product.ProductDevices
                },
                AvailableIngredients = new ObservableCollection<IngredientDTO>(_availableIngredients),
                AvailableDevices = new ObservableCollection<DeviceDTO>(_availableDevices),
                CustomCloseButtonText = "Hủy",
                CustomPrimaryButtonText = "Cập nhật"
            };

            dialog.Closed += async (s, args) =>
            {
                if (dialog.Result == null) return;

                var dto = new ProductDTO
                {
                    ProductId = product.ProductId,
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
                    int idx = ProductViewModel.Products.IndexOf(product);
                    ProductViewModel.Update(idx, dto);
                }
            };

            await dialog.ShowAsync();
        }


        // Deletes the selected product.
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

        // Enables or disables Edit and Delete buttons based on selection.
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

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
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
        public ProductCollectionViewModel ProductViewModel { get; set; } = new();

        // Collection to track the ingredients selected for the new product.
        public ObservableCollection<ProductIngredientViewModel> SelectedIngredients { get; set; } = new();

        // Collection to track the devices selected for the new product.
        public ObservableCollection<ProductDeviceViewModel> SelectedDevices { get; set; } = new();

        /// <summary>
        /// -2: No item selected
        /// -1: Last item selected
        /// 0: First item selected
        /// ...
        /// </summary>
        private int _lastSelectedIndex = -2;

        public ProductPage()
        {
            this.InitializeComponent();
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            await LoadIngredients();
            await LoadDevices();
            PagingBar.PagingInfo.PageSize = 20;
        }

        private async Task LoadProducts(int offset, int limit)
        {
            var productService = ServicesProvider.GetService<IProductService>()!;
            var res = await productService.GetAll(offset, limit);
            ProductViewModel.Clear();

            foreach (var productDto in res.Item1)
            {
                var previewImage = await productService.GetFileAsync(productDto.ImageUrl ?? "");
                if (previewImage != null)
                {
                    // TODO: Handle the preview image
                    Debug.WriteLine("Preview image found for product: " + productDto.ProductId
                                                                        + " with size: " + previewImage.Length);
                }
                ProductViewModel.Add(productDto, previewImage);
            }

            PagingBar.PagingInfo.TotalItems = res.Item2;
            if (_lastSelectedIndex < -1)
                return;
            if (_lastSelectedIndex == -1)
                ProductsListView.SelectedIndex = ProductViewModel.Products.Count - 1;
            else if (_lastSelectedIndex < ProductViewModel.Products.Count)
                ProductsListView.SelectedIndex = _lastSelectedIndex;
            else
                ProductsListView.SelectedIndex = ProductViewModel.Products.Count - 1;
            _lastSelectedIndex = -2;
        }

        private async Task LoadIngredients()
        {
            var ingredientService = ServicesProvider.GetService<IIngredientService>()!;
            var ingredients = await ingredientService.GetAll(0, 0);
            ProductCollectionViewModel.AvailableIngredients.Clear();
            foreach (var ingredientDto in ingredients.Item1)
            {
                ProductCollectionViewModel.AvailableIngredients.Add(ingredientDto);
            }
        }

        private async Task LoadDevices()
        {
            var deviceService = ServicesProvider.GetService<IDeviceService>()!;
            // Assuming GetAll returns a tuple: (List<DeviceDTO>, int totalItems)
            var devices = await deviceService.GetAll(0, 0);
            ProductCollectionViewModel.AvailableDevices.Clear();
            foreach (var deviceDto in devices.Item1)
            {
                ProductCollectionViewModel.AvailableDevices.Add(deviceDto);
            }
        }

        private async void ButtonAddProductDialog_OnClick(object sender, RoutedEventArgs e)
        {
            var dialog = new ProductDialog
            {
                Title = "Thêm sản phẩm",
                XamlRoot = this.XamlRoot,
                AvailableIngredients = ProductCollectionViewModel.AvailableIngredients,
                AvailableDevices = ProductCollectionViewModel.AvailableDevices,
                CustomCloseButtonText = "Hủy",
                CustomPrimaryButtonText = "Thêm",
                Product = new()
            };

            dialog.ButtonOkClick += async value =>
            {
                var viewModel = (ProductViewModel)value;
                var dto = viewModel.ToDTO();
                dto.ProductId = Guid.NewGuid();
                var productService = ServicesProvider.GetService<IProductService>()!;
                var res = await productService.Add(dto);
                if (!res)
                {
                    // TODO: show error message
                    return;
                }

                if (viewModel.PreviewImage != null)
                    await productService.UploadFileAsync(dto.ProductId, "product",
                        "preview" + "_" + dto.ProductId, viewModel.PreviewImage);
                _lastSelectedIndex = 0;
                PagingBar.PagingInfo.ForceSetPage(1);
            };

            await dialog.ShowAsync();
        }



        private async void ButtonEditProductDialog_OnClick(object sender, RoutedEventArgs e)
        {
            if (ProductsListView.SelectedItem == null)
                return;

            var productVm = (ProductViewModel)ProductsListView.SelectedItem;
            var dialog = new ProductDialog
            {
                Title = "Cập nhật sản phẩm",
                XamlRoot = XamlRoot,
                AvailableIngredients = ProductCollectionViewModel.AvailableIngredients,
                AvailableDevices = ProductCollectionViewModel.AvailableDevices,
                CustomCloseButtonText = "Hủy",
                CustomPrimaryButtonText = "Cập nhật",
                Product = productVm
            };

            dialog.ButtonOkClick += async (value) =>
            {
                var viewModel = (ProductViewModel)value;
                var dto = viewModel.ToDTO();
                var productService = ServicesProvider.GetService<IProductService>()!;
                if (viewModel.PreviewImage != null)
                    await productService.UploadFileAsync(dto.ProductId, "product",
                        "preview" + "_" + dto.ProductId, viewModel.PreviewImage);

                var res = await productService.Update(dto);
                if (!res)
                {
                    // TODO: show error message
                    _lastSelectedIndex = ProductsListView.SelectedIndex;
                    PagingBar.PagingInfo.ForceRefresh();
                }
                else
                {
                    _lastSelectedIndex = 0;
                    PagingBar.PagingInfo.ForceSetPage(1);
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
            bool res = await productService.DeleteById(product.ProductId);
            if (!res)
            {
                // TODO: show error message
                _lastSelectedIndex = ProductsListView.SelectedIndex;
                PagingBar.PagingInfo.ForceRefresh();
            }
            else
            {
                if (ProductsListView.SelectedIndex == 0
                    && PagingBar.PagingInfo.CurrentPage > 1)
                    _lastSelectedIndex = -1;
                else
                    _lastSelectedIndex = ProductsListView.SelectedIndex;
                PagingBar.PagingInfo.ForceRefresh();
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

        private async void ViewProductDetails_OnClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is ProductViewModel product)
            {
                var detailsDialog = new ProductDetailsDialog
                {
                    XamlRoot = this.XamlRoot,
                    Product = product,
                };

                detailsDialog.InitializeLists();

                await detailsDialog.ShowAsync();
            }
        }

    }

}

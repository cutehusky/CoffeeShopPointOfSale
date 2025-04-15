using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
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

        public static ObservableCollection<IngredientDTO> AvailableIngredients { get; } = new();
        public static ObservableCollection<DeviceDTO> AvailableDevices { get; } = new();

        private ProductStatusFilter _filter = ProductStatusFilter.All;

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
            var res = await productService.GetAll(offset, limit, (int)_filter);
            ProductViewModel.Clear();

            foreach (var productDto in res.Item1)
            {
                var previewImage = await productService.GetFileAsync(productDto.ImageUrl ?? "");
                if (previewImage != null)
                {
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
            var ingredients = await ingredientService.GetAll(0, 0, 0);
            AvailableIngredients.Clear();
            foreach (var ingredientDto in ingredients.Item1)
            {
                AvailableIngredients.Add(ingredientDto);
            }
        }

        private async Task LoadDevices()
        {
            var deviceService = ServicesProvider.GetService<IDeviceService>()!;
            // Assuming GetAll returns a tuple: (List<DeviceDTO>, int totalItems)
            var devices = await deviceService.GetAll(0, 0, 0);
            AvailableDevices.Clear();
            foreach (var deviceDto in devices.Item1)
            {
                AvailableDevices.Add(deviceDto);
            }
        }

        private void ButtonAddProductDialog_OnClick(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(ProductFormPage), new FormContent()
            {
                ButtonOkClick = ButtonAdd_OnClick,
                ButtonCancelClick = (value) => { Frame.Navigate(GetType()); },
                CustomPrimaryButtonText = "Thêm",
                CustomCloseButtonText = "Hủy",
                Title = "Thêm sản phẩm",
                FormValue = new ProductViewModel()
            });
        }

        private async void ButtonAdd_OnClick(object value)
        {
            var productService = ServicesProvider.GetService<IProductService>()!;
            var product = (ProductViewModel)value;
            var productDTO = product.ToDTO();
            productDTO.ProductId = Guid.NewGuid();
            var res = await productService.Add(productDTO);
            if (!res)
            {
                // TODO: show error message
            }
            else
            {
                if (product.PreviewImage != null)
                    await productService.UploadFileAsync(productDTO.ProductId, "product",
                        "preview" + "_" + productDTO.ProductId, product.PreviewImage);
            }
            Frame.Navigate(GetType());
        }


        private void ButtonEditProductDialog_OnClick(object sender, RoutedEventArgs e)
        {
            if (ProductsListView.SelectedItem == null)
                return;
            Frame.Navigate(typeof(ProductFormPage), new FormContent()
            {
                ButtonOkClick = ButtonEdit_OnClick,
                ButtonCancelClick = (value) => { Frame.Navigate(GetType()); },
                CustomPrimaryButtonText = "Cập nhật",
                CustomCloseButtonText = "Hủy",
                Title = "Cập nhật sản phẩm",
                FormValue = ProductsListView.SelectedItem
            });
        }

        private async void ButtonEdit_OnClick(object value)
        {
            var productService = ServicesProvider.GetService<IProductService>()!;
            var product = (ProductViewModel)value;
            var productDTO = product.ToDTO();
            var res = await productService.Update(productDTO);
            if (product.PreviewImage != null)
                await productService.UploadFileAsync(productDTO.ProductId, "product",
                    "preview" + "_" + productDTO.ProductId, product.PreviewImage);
            if (!res)
            {
                // TODO: show error message
            }
            Frame.Navigate(GetType());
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

                await detailsDialog.ShowAsync();
            }
        }

        private void StateFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox)
            {
                _filter = (ProductStatusFilter)comboBox.SelectedIndex;
                if (PagingBar != null && PagingBar.PagingInfo != null)
                    PagingBar.PagingInfo.ForceSetPage(1);
            }
        }
    }

}

using CoffeeShopPointOfSale.Services.Interfaces;
using CoffeeShopPointOfSale.Services;
using CoffeeShopPointOfSale.ViewModels;
using DTO;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using Windows.Storage.Streams;
using WinRT.Interop;

namespace CoffeeShopPointOfSale.Views
{
    /// <summary>
    /// A form page for editing or creating a product.
    /// </summary>
    public sealed partial class ProductFormPage : CustomFormPage
    {
        public ObservableCollection<IngredientDTO> AvailableIngredients { get; set; } = new();
        public ObservableCollection<DeviceDTO> AvailableDevices { get; set; } = new();

        public ProductViewModel Product
        {
            get => (ProductViewModel)FormValue;
            set
            {
                FormValue = value;
                if (value.PreviewImage != null)
                {
                    _ = SetImagePreviewSource(value.PreviewImage.AsRandomAccessStream());
                }
                else
                {
                    DisableImagePreview();
                }
            }
        }

        public ProductFormPage()
        {
            this.InitializeComponent();
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            if (e.Parameter is FormContent formContent)
            {
                ButtonOkClick += formContent.ButtonOkClick;
                ButtonCancelClick += formContent.ButtonCancelClick;
                CustomPrimaryButtonText = formContent.CustomPrimaryButtonText;
                CustomCloseButtonText = formContent.CustomCloseButtonText;
                Title = formContent.Title;
                var productViewModel = formContent.FormValue as ProductViewModel;
                if (productViewModel != null)
                {
                    Product = productViewModel;
                }
            }
            await LoadIngredients();
            await LoadDevices();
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

        private async Task SetImagePreviewSource(IRandomAccessStream stream)
        {
            var bitmapImage = new BitmapImage();
            await bitmapImage.SetSourceAsync(stream);
            ProductImagePreview.Source = bitmapImage;
            ProductImagePreview.Visibility = Visibility.Visible;
            NoImageText.Visibility = Visibility.Collapsed;
            stream.Seek(0);
        }

        private void DisableImagePreview()
        {
            ProductImagePreview.Visibility = Visibility.Collapsed;
            NoImageText.Visibility = Visibility.Visible;
        }

        private async void UploadImageButton_Click(object sender, RoutedEventArgs e)
        {
            var app = Application.Current as App;
            if (app?.MWindow != null)
            {
                var hwnd = WindowNative.GetWindowHandle(app.MWindow);
                var picker = new Windows.Storage.Pickers.FileOpenPicker();
                InitializeWithWindow.Initialize(picker, hwnd);

                picker.ViewMode = Windows.Storage.Pickers.PickerViewMode.Thumbnail;
                picker.SuggestedStartLocation = Windows.Storage.Pickers.PickerLocationId.PicturesLibrary;
                picker.FileTypeFilter.Add(".jpg");
                picker.FileTypeFilter.Add(".jpeg");
                picker.FileTypeFilter.Add(".png");

                var file = await picker.PickSingleFileAsync();
                if (file != null)
                {
                    var stream = await file.OpenAsync(Windows.Storage.FileAccessMode.Read);
                    await SetImagePreviewSource(stream);
                    Product.PreviewImage = stream.AsStreamForRead();
                }
                else
                {
                    if (Product.PreviewImage != null)
                    {
                        await SetImagePreviewSource(Product.PreviewImage.AsRandomAccessStream());
                    }
                    else
                    {
                        DisableImagePreview();
                    }
                }
            }
            else
            {
                throw new InvalidOperationException("MainWindow is not initialized or accessible.");
            }
        }

        private void ButtonAddIngredient_OnClick(object sender, RoutedEventArgs e)
        {
            if (IngredientComboBox.SelectedItem is IngredientDTO ingredient &&
                float.TryParse(IngredientAmountNumberBox.Text, out float amount))
            {
                // Check if the ingredient is already added. Update the quantity if yes.
                foreach (var existing in Product.ProductIngredientInstances)
                {
                    if (existing.IngredientId == ingredient.IngredientId)
                    {
                        existing.Amount += amount;
                        return;
                    }
                }

                // Otherwise, add a new ingredient instance.
                Product.ProductIngredientInstances.Add(new ProductIngredientViewModel
                {
                    IngredientId = ingredient.IngredientId,
                    Name = ingredient.Name ?? string.Empty,
                    Amount = amount
                });
                IngredientComboBox.SelectedItem = null;
                IngredientAmountNumberBox.Value = 1;
            }
        }

        private void ButtonRemoveIngredient_OnClick(object sender, RoutedEventArgs e)
        {
            if (((FrameworkElement)sender).Tag is ProductIngredientViewModel ingredient)
            {
                Product.ProductIngredientInstances.Remove(ingredient);
            }
        }

        private void ButtonAddDevice_OnClick(object sender, RoutedEventArgs e)
        {
            if (DeviceComboBox.SelectedItem is DeviceDTO device)
            {
                // Avoid duplicates if necessary.
                foreach (var existing in Product.ProductDeviceInstances)
                {
                    if (existing.DeviceId == device.DeviceId)
                        return;
                }

                Product.ProductDeviceInstances.Add(new ProductDeviceViewModel
                {
                    DeviceId = device.DeviceId,
                    Name = device.Name ?? string.Empty
                });
                DeviceComboBox.SelectedItem = null;
            }
        }

        private void ButtonRemoveDevice_OnClick(object sender, RoutedEventArgs e)
        {
            if (((FrameworkElement)sender).Tag is ProductDeviceViewModel device)
            {
                Product.ProductDeviceInstances.Remove(device);
            }
        }

        private void ProductsDataGrid_OnSelectionChanged(object sender, Microsoft.UI.Xaml.Controls.SelectionChangedEventArgs e)
        {

        }

        override protected bool CheckValid()
        {
            if (Product.Name.Length == 0 || Product.Name.Trim().Length == 0)
                return false;
            if (Product.Price <= 0)
                return false;
            if (Product.Category.Length == 0 || Product.Category.Trim().Length == 0)
                return false;
            if (Product.EstimatedPrepTime < 0)
                return false;
            if (Product.Description.Length == 0 || Product.Description.Trim().Length == 0)
                return false;
            return true;
        }
    }
}

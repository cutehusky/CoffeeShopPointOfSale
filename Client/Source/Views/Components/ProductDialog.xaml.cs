using CoffeeShopPointOfSale.ViewModels;
using DTO;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using WinRT.Interop;

namespace CoffeeShopPointOfSale.Views.Components
{
    public sealed partial class ProductDialog : CustomContentDialog
    {
        public ObservableCollection<IngredientDTO> AvailableIngredients { get; set; }
        public ObservableCollection<DeviceDTO> AvailableDevices { get; set; }
    
        public ProductViewModel Product
        {
            get => (ProductViewModel)FormValue;
            set => FormValue = value;
        }
        

        public ProductDialog()
        {
            InitializeComponent();
        }

        private void ButtonAddIngredient_OnClick(object sender, RoutedEventArgs e)
        {
            if (IngredientComboBox.SelectedItem is IngredientDTO ingredient &&
                float.TryParse(IngredientAmountTextBox.Text, out float amount))
            {
                Product.ProductIngredientInstances
                    .Add(new ProductIngredientViewModel
                    {
                        IngredientId = ingredient.IngredientId,
                        Name = ingredient.Name,
                        Amount = amount
                    });
                IngredientComboBox.SelectedItem = null;
                IngredientAmountTextBox.Value = 1;
            }
        }


        private void ButtonRemoveIngredient_OnClick(object sender, RoutedEventArgs e)
        {
            if (((FrameworkElement)sender).DataContext is ProductIngredientViewModel ingredient)
                Product.ProductIngredientInstances.Remove(ingredient);
        }

        private void ButtonAddDevice_OnClick(object sender, RoutedEventArgs e)
        {
            if (DeviceComboBox.SelectedItem is DeviceDTO device)
            {
                Product.ProductDeviceInstances.Add(new ProductDeviceViewModel
                {
                    DeviceId = device.DeviceId,
                    Name = device.Name ?? ""
                });
                DeviceComboBox.SelectedItem = null;
            }
        }

        private void ButtonRemoveDevice_OnClick(object sender, RoutedEventArgs e)
        {
            if (((FrameworkElement)sender).DataContext is ProductDeviceViewModel device)
                Product.ProductDeviceInstances.Remove(device);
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
                    ProductImagePreview.Visibility = Visibility.Visible;
                    NoImageText.Visibility = Visibility.Collapsed;

                    var stream = await file.OpenAsync(Windows.Storage.FileAccessMode.Read);
                    var bitmapImage = new BitmapImage();
                    await bitmapImage.SetSourceAsync(stream);
                    ProductImagePreview.Source = bitmapImage;
                }
                else
                {
                    ProductImagePreview.Visibility = Visibility.Collapsed;
                    NoImageText.Visibility = Visibility.Visible;
                }
            }
            else
            {
                throw new InvalidOperationException("MainWindow is not initialized or accessible.");
            }
        }
    }

    public class ProductDialogResult
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public float? Price { get; set; }
        public int? EstimatedPrepTime { get; set; }
        public string Description { get; set; }
        public List<(Guid IngredientId, float Amount)> SelectedIngredients { get; set; }
        public List<Guid> SelectedDevices { get; set; }
    }

}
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
        public ObservableCollection<IngredientSelectionViewModel> SelectedIngredients { get; set; } = new();
        public ObservableCollection<DeviceSelectionViewModel> SelectedDevices { get; set; } = new();

        public ProductViewModel Product
        {
            get => (ProductViewModel)FormValue;
            set
            {
                FormValue = value;
                InitializeSelections();
            }

        }

        private void InitializeSelections()
        {
            SelectedIngredients.Clear();
            SelectedDevices.Clear();

            // Populate ingredients from product
            if (Product?.ProductIngredients != null)
            {
                foreach (var (ingredientId, amount) in Product.ProductIngredients)
                {
                    var ingredient = AvailableIngredients.FirstOrDefault(i => i.IngredientId == ingredientId);
                    if (ingredient != null)
                    {
                        SelectedIngredients.Add(new IngredientSelectionViewModel
                        {
                            IngredientId = ingredientId,
                            Name = ingredient.Name,
                            Amount = amount
                        });
                    }
                }
            }

            // Populate devices from product
            if (Product?.ProductDevices != null)
            {
                foreach (var deviceId in Product.ProductDevices)
                {
                    var device = AvailableDevices.FirstOrDefault(d => d.DeviceId == deviceId);
                    if (device != null)
                    {
                        SelectedDevices.Add(new DeviceSelectionViewModel
                        {
                            DeviceId = deviceId,
                            Name = device.Name
                        });
                    }
                }
            }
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
                SelectedIngredients.Add(new IngredientSelectionViewModel
                {
                    IngredientId = ingredient.IngredientId,
                    Name = ingredient.Name,
                    Amount = amount
                });
                IngredientComboBox.SelectedItem = null;
                IngredientAmountTextBox.Text = "";
            }
        }


        private void ButtonRemoveIngredient_OnClick(object sender, RoutedEventArgs e)
        {
            if (((FrameworkElement)sender).DataContext is IngredientSelectionViewModel ingredient)
                SelectedIngredients.Remove(ingredient);
        }

        private void ButtonAddDevice_OnClick(object sender, RoutedEventArgs e)
        {
            if (DeviceComboBox.SelectedItem is DeviceDTO device)
            {
                SelectedDevices.Add(new DeviceSelectionViewModel
                {
                    DeviceId = device.DeviceId,
                    Name = device.Name
                });
                DeviceComboBox.SelectedItem = null;
            }
        }

        private void ButtonRemoveDevice_OnClick(object sender, RoutedEventArgs e)
        {
            if (((FrameworkElement)sender).DataContext is DeviceSelectionViewModel device)
                SelectedDevices.Remove(device);
        }

        public ProductDialogResult Result { get; private set; }

        private void ButtonOK_OnClick(object sender, RoutedEventArgs e)
        {
            Result = new ProductDialogResult
            {
                Name = ProductNameTextBox.Text,
                Category = ProductCategoryTextBox.Text,
                Price = float.TryParse(ProductPriceTextBox.Text, out float p) ? p : (float?)null,
                EstimatedPrepTime = int.TryParse(EstimatedPrepTimeTextBox.Text, out int t) ? t : (int?)null,
                Description = ProductDescriptionTextBox.Text,
                SelectedIngredients = SelectedIngredients.Select(i => (i.IngredientId, i.Amount)).ToList(),
                SelectedDevices = SelectedDevices.Select(d => d.DeviceId).ToList()
            };
            Hide();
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

    public class IngredientSelectionViewModel
    {
        public Guid IngredientId { get; set; }
        public string Name { get; set; }
        public float Amount { get; set; }
    }

    public class DeviceSelectionViewModel
    {
        public Guid DeviceId { get; set; }
        public string Name { get; set; }
    }
}
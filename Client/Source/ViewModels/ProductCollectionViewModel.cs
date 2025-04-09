using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using DTO;
using Microsoft.UI.Xaml.Media.Imaging;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class ProductCollectionViewModel
    {
        public static ObservableCollection<IngredientDTO> AvailableIngredients { get; } = new();
        public static ObservableCollection<DeviceDTO> AvailableDevices { get; } = new();

        public ObservableCollection<ProductViewModel> Products { get; set; } = new();

        // Keep the existing DTO-based Add method
        public async void Add(ProductDTO productDto, Stream? preview)
        {
            var vm = ProductViewModel.FromDTO(productDto);
            vm.PreviewImage = preview;
            if (preview != null)
            {
                var bmpImage = new BitmapImage();
                var randomAccessStream = preview.AsRandomAccessStream();
                await bmpImage.SetSourceAsync(randomAccessStream);
                vm.PreviewBitmap = bmpImage;
                randomAccessStream.Seek(0);
            }
            Products.Add(vm);
        }

        // Updates the product at the given index using the provided ProductDTO
        public void Update(int idx, ProductDTO productDto)
        {
            throw new NotImplementedException();
        }

        // Existing methods remain the same
        public void Clear() => Products.Clear();
        public void RemoveAt(int idx) => Products.RemoveAt(idx);
    }
}
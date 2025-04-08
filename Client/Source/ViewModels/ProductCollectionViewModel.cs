using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using DTO;

namespace CoffeeShopPointOfSale.ViewModels
{
    public class ProductCollectionViewModel
    {
        public static ObservableCollection<IngredientDTO> AvailableIngredients { get; } = new();
        public static ObservableCollection<DeviceDTO> AvailableDevices { get; } = new();

        public ObservableCollection<ProductViewModel> Products { get; set; } = new();

        // Keep the existing DTO-based Add method
        public void Add(ProductDTO productDto)
        {
            Products.Add(ProductViewModel.FromDTO(productDto));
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